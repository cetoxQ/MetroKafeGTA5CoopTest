using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Web.Script.Serialization;

namespace MetroKafe.CoopPanel;

// GitHub Releases üzerinden güncelleme. Bir sürümün geçerli sayılması için içinde iki exe ve
// SHA256SUMS.txt bulunmalı; indirilen her dosya bu listedeki özetle karşılaştırılır.
internal static class Updater
{
	public const string Repo = "cetoxQ/MetroKafeGTA5CoopTest";
	public const string LauncherFile = "IKYGCoopTest.exe";
	public const string PanelFile = "IKYGCoopPanel.exe";
	private const string SumsFile = "SHA256SUMS.txt";
	private const string NewSuffix = ".yeni";
	private const string OldSuffix = ".eski";

	public static readonly string[] Files = { LauncherFile, PanelFile };

	public class Release
	{
		public string Tag;
		public Version Version;
		public string Notes;
		public string Page;
		public Dictionary<string, string> Assets;
	}

	public static string Dir => Path.GetDirectoryName(PanelPath);

	public static string PanelPath => Assembly.GetExecutingAssembly().Location;

	public static string LauncherPath => Path.Combine(Dir, LauncherFile);

	public static Version PanelVersion => FileVersion(PanelPath);

	public static Version LauncherVersion => File.Exists(LauncherPath) ? FileVersion(LauncherPath) : null;

	private static Version FileVersion(string path)
	{
		FileVersionInfo v = FileVersionInfo.GetVersionInfo(path);
		return new Version(v.FileMajorPart, v.FileMinorPart, v.FileBuildPart);
	}

	public static string Show(Version v)
	{
		return v == null ? "yok" : "v" + v.ToString(3);
	}

	private static WebClient Client()
	{
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		WebClient c = new WebClient();
		c.Headers[HttpRequestHeader.UserAgent] = "IKYGCoopPanel/" + Show(PanelVersion);
		return c;
	}

	public static Release Latest()
	{
		string json;
		using (WebClient c = Client())
		{
			c.Headers[HttpRequestHeader.Accept] = "application/vnd.github+json";
			c.Encoding = System.Text.Encoding.UTF8;
			try
			{
				json = c.DownloadString("https://api.github.com/repos/" + Repo + "/releases/latest");
			}
			catch (WebException ex) when ((ex.Response as HttpWebResponse)?.StatusCode == HttpStatusCode.NotFound)
			{
				throw new InvalidOperationException("GitHub'da henüz yayınlanmış bir sürüm yok.");
			}
		}
		Dictionary<string, object> d = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
		string tag = (string)d["tag_name"];
		if (!Version.TryParse(tag.TrimStart('v', 'V'), out Version version))
		{
			throw new InvalidOperationException("Sürüm etiketi okunamadı: " + tag);
		}
		Release r = new Release
		{
			Tag = tag,
			Version = new Version(version.Major, version.Minor, Math.Max(version.Build, 0)),
			Notes = d.TryGetValue("body", out object body) ? (body as string ?? "") : "",
			Page = d.TryGetValue("html_url", out object page) ? (page as string ?? "") : "",
			// JavaScriptSerializer dizileri ArrayList olarak verir.
			Assets = ((System.Collections.IEnumerable)d["assets"]).Cast<Dictionary<string, object>>().ToDictionary(a => (string)a["name"], a => (string)a["browser_download_url"], StringComparer.OrdinalIgnoreCase)
		};
		string missing = string.Join(", ", Files.Concat(new[] { SumsFile }).Where(f => !r.Assets.ContainsKey(f)));
		if (missing != "")
		{
			throw new InvalidOperationException(tag + " sürümünde eksik dosya var: " + missing);
		}
		return r;
	}

	public static bool Needed(Release r)
	{
		return r.Version > PanelVersion || LauncherVersion == null || r.Version > LauncherVersion;
	}

	// Dosyaları ".yeni" uzantısıyla indirir ve özetlerini denetler. Bir şey ters giderse hiçbir dosyaya dokunulmaz.
	public static void Download(Release r, Action<string> log)
	{
		Dictionary<string, string> sums;
		using (WebClient c = Client())
		{
			sums = Sums(c.DownloadString(r.Assets[SumsFile]));
		}
		foreach (string f in Files)
		{
			if (!sums.TryGetValue(f, out string want))
			{
				throw new InvalidOperationException(SumsFile + " içinde " + f + " yok.");
			}
			string tmp = Path.Combine(Dir, f + NewSuffix);
			log(f + " indiriliyor...");
			using (WebClient c = Client())
			{
				c.DownloadFile(r.Assets[f], tmp);
			}
			string got = Sha256(tmp);
			if (!got.Equals(want, StringComparison.OrdinalIgnoreCase))
			{
				File.Delete(tmp);
				throw new InvalidOperationException(f + " bozuk indi (SHA256 tutmuyor). Güncelleme yapılmadı.");
			}
			log(f + " indirildi, SHA256 doğru.");
		}
	}

	private static Dictionary<string, string> Sums(string text)
	{
		Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string line in text.Split('\n'))
		{
			string[] p = line.Trim().Split(new[] { ' ', '\t', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (p.Length == 2 && p[0].Length == 64)
			{
				d[p[1]] = p[0];
			}
		}
		return d;
	}

	public static string Sha256(string path)
	{
		using SHA256 sha = SHA256.Create();
		using FileStream s = File.OpenRead(path);
		return BitConverter.ToString(sha.ComputeHash(s)).Replace("-", "");
	}

	public static Process[] RunningLaunchers()
	{
		return Process.GetProcessesByName(Path.GetFileNameWithoutExtension(LauncherFile)).Where(p =>
		{
			try
			{
				return string.Equals(Path.GetFullPath(p.MainModule.FileName), Path.GetFullPath(LauncherPath), StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception)
			{
				return true;
			}
		}).ToArray();
	}

	// Çalışan bir exe silinemez ama yeniden adlandırılabilir: eskisi ".eski" olur, yenisi yerine geçer.
	// Yerine koyma başarısız olursa eskisi geri alınır.
	public static void Swap(string target)
	{
		string tmp = target + NewSuffix;
		string old = target + OldSuffix;
		Delete(old);
		bool had = File.Exists(target);
		if (had)
		{
			File.Move(target, old);
		}
		try
		{
			File.Move(tmp, target);
		}
		catch (Exception)
		{
			if (had)
			{
				File.Move(old, target);
			}
			throw;
		}
	}

	public static void Discard()
	{
		foreach (string f in Files)
		{
			Delete(Path.Combine(Dir, f + NewSuffix));
		}
	}

	// Güncellemeden kalan ".eski" dosyaları temizler. Eski panel henüz kapanıyor olabilir, birkaç kez dener.
	public static void Sweep()
	{
		foreach (string f in Files)
		{
			string old = Path.Combine(Dir, f + OldSuffix);
			for (int i = 0; i < 20 && File.Exists(old); i++)
			{
				if (!Delete(old))
				{
					Thread.Sleep(500);
				}
			}
		}
	}

	private static bool Delete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.SetAttributes(path, FileAttributes.Normal);
				File.Delete(path);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
