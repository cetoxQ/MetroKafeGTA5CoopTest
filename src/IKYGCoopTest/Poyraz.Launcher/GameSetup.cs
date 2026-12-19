using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Poyraz.Launcher;

public class GameSetup
{
	public const string LanFolder = "scripts_lan";

	private const string Off = ".poyraz-kapali";

	private const string EnhancedExe = "GTA5_Enhanced.exe";

	private static readonly string[] Loaders = new string[3] { "dinput8.dll", "xinput1_4.dll", "dsound.dll" };

	private const string NoBattlEye = "-nobattleye";

	private const string Ini = "ScriptHookVDotNet.ini";

	public string Dir;

	public static readonly string[] Starters = new string[3] { "PlayGTAV.exe", "GTAVLauncher.exe", "PlayGTAV.bat" };

	public string Prefer = "";

	public string[] Available
	{
		get
		{
			if (!(Dir == ""))
			{
				return (from f in Starters
					where File.Exists(P(f))
					orderby (!f.Equals(Prefer, StringComparison.OrdinalIgnoreCase)) ? 1 : 0
					select f).ToArray();
			}
			return new string[0];
		}
	}

	public string Starter => Available.FirstOrDefault() ?? "";

	public bool Enhanced
	{
		get
		{
			if (Dir != "")
			{
				return File.Exists(P("GTA5_Enhanced.exe"));
			}
			return false;
		}
	}

	public string Title
	{
		get
		{
			if (!Enhanced)
			{
				return "GTA V Legacy";
			}
			return "GTA V Enhanced";
		}
	}

	public bool HasGame
	{
		get
		{
			if (Starter != "")
			{
				if (!File.Exists(P("GTA5.exe")))
				{
					return Enhanced;
				}
				return true;
			}
			return false;
		}
	}

	public string LoaderName
	{
		get
		{
			if (!Enhanced)
			{
				return "dinput8.dll";
			}
			return "xinput1_4.dll";
		}
	}

	public bool HasHook
	{
		get
		{
			if (HasGame && File.Exists(P("ScriptHookV.dll")))
			{
				return Loaders.Any((string f) => f == "dinput8.dll" != Enhanced && (IsLoader(f) || IsLoader(f + ".poyraz-kapali")));
			}
			return false;
		}
	}

	public bool HasDotNet
	{
		get
		{
			if (HasGame && File.Exists(P("ScriptHookVDotNet.asi")))
			{
				return File.Exists(P("ScriptHookVDotNet3.dll"));
			}
			return false;
		}
	}

	public string DotNetVersion
	{
		get
		{
			if (!HasDotNet)
			{
				return "";
			}
			return FileVersionInfo.GetVersionInfo(P("ScriptHookVDotNet3.dll")).FileVersion ?? "";
		}
	}

	public string HookVersion
	{
		get
		{
			if (!HasHook)
			{
				return "";
			}
			return FileVersionInfo.GetVersionInfo(P("ScriptHookV.dll")).FileVersion ?? "";
		}
	}

	public bool HookTooOld
	{
		get
		{
			try
			{
				string path = P("ScriptHookV.log");
				string path2 = P("ScriptHookV.dll");
				if (!HasHook || !File.Exists(path))
				{
					return false;
				}
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
				return File.GetLastWriteTimeUtc(path2) < lastWriteTimeUtc && File.GetCreationTimeUtc(path2) < lastWriteTimeUtc && File.ReadAllText(path).Contains("Unknown game version");
			}
			catch (IOException)
			{
				return false;
			}
		}
	}

	public string DotNetMin
	{
		get
		{
			if (!Enhanced)
			{
				return "3.6";
			}
			return "3.7";
		}
	}

	public bool DotNetOk
	{
		get
		{
			if (Version.TryParse(DotNetVersion, out var result))
			{
				return result >= new Version(DotNetMin);
			}
			return false;
		}
	}

	public bool NoMinHook
	{
		get
		{
			if (Enhanced && Version.TryParse(DotNetVersion, out var result) && result >= new Version(3, 9))
			{
				return !File.Exists(P("MinHook.x64.dll"));
			}
			return false;
		}
	}

	public bool HasLanMod
	{
		get
		{
			if (HasGame)
			{
				return File.Exists(P("scripts_lan\\PoyrazLan.dll"));
			}
			return false;
		}
	}

	public GameSetup(string dir)
	{
		Dir = dir ?? "";
	}

	private string P(string f)
	{
		return Path.Combine(Dir, f);
	}

	public static bool Starting(DateTime since)
	{
		string[] array = new string[4] { "PlayGTAV", "GTAVLauncher", "LauncherPatcher", "Launcher" };
		foreach (string text in array)
		{
			Process[] processesByName = Process.GetProcessesByName(text);
			foreach (Process process in processesByName)
			{
				using (process)
				{
					if (text != "Launcher")
					{
						return true;
					}
					try
					{
						if (process.StartTime >= since)
						{
							return true;
						}
					}
					catch (Exception)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool IsLoader(string f)
	{
		if (!File.Exists(P(f)))
		{
			return false;
		}
		if (f.StartsWith("dinput8"))
		{
			return true;
		}
		try
		{
			byte[] bytes = File.ReadAllBytes(P(f));
			string text = Encoding.GetEncoding(28591).GetString(bytes).ToLowerInvariant();
			return text.Contains(".asi") || text.Contains(".\0a\0s\0i\0");
		}
		catch (IOException)
		{
			return false;
		}
	}

	public static bool IsRunning()
	{
		if (Process.GetProcessesByName("GTA5").Length == 0)
		{
			return Process.GetProcessesByName("GTA5_Enhanced").Length != 0;
		}
		return true;
	}

	public static string Kill()
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		DateTime dateTime = DateTime.UtcNow.AddSeconds(12.0);
		while (num < 2 && DateTime.UtcNow < dateTime)
		{
			bool flag3 = false;
			string[] array = new string[6] { "PlayGTAV", "GTAVLauncher", "GTA5_BE", "GTA5_Enhanced_BE", "GTA5", "GTA5_Enhanced" };
			for (int i = 0; i < array.Length; i++)
			{
				Process[] processesByName = Process.GetProcessesByName(array[i]);
				foreach (Process process in processesByName)
				{
					using (process)
					{
						flag3 = (flag = true);
						try
						{
							process.Kill();
							process.WaitForExit(3000);
						}
						catch (Win32Exception ex)
						{
							if (ex.NativeErrorCode == 5)
							{
								flag2 = true;
							}
						}
						catch (InvalidOperationException)
						{
						}
					}
				}
			}
			num = ((!flag3) ? (num + 1) : 0);
			Thread.Sleep(400);
		}
		if (!IsRunning())
		{
			if (!flag)
			{
				return "Oyun zaten kapalıydı";
			}
			return "Oyun kapatıldı";
		}
		if (!flag2)
		{
			return "Kapatılamadı: oyun yanıt vermiyor";
		}
		return "Kapatılamadı: oyun yönetici olarak açılmış";
	}

	public static string Here()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
			int num = 0;
			while (num < 3 && !string.IsNullOrEmpty(directoryName))
			{
				if (new GameSetup(directoryName).HasGame)
				{
					return directoryName;
				}
				num++;
				directoryName = Path.GetDirectoryName(directoryName);
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	private static bool Is(GameSetup g, bool enhanced)
	{
		if (g.HasGame)
		{
			return g.Enhanced == enhanced;
		}
		return false;
	}

	public static string FindGame(bool enhanced)
	{
		string text = Here();
		if (text != "" && Is(new GameSetup(text), enhanced))
		{
			return text;
		}
		string[] array = new string[7] { "", "Games", "Oyunlar", "Program Files\\Rockstar Games", "Program Files\\Epic Games", "Program Files (x86)\\Steam\\steamapps\\common", "SteamLibrary\\steamapps\\common" };
		string text2 = "";
		foreach (DriveInfo item in from x in DriveInfo.GetDrives()
			where x.IsReady && x.DriveType != DriveType.CDRom
			select x)
		{
			string[] array2 = array;
			foreach (string path in array2)
			{
				string[] array3 = Folders(Path.Combine(item.RootDirectory.FullName, path));
				foreach (string text3 in array3)
				{
					GameSetup gameSetup = new GameSetup(text3);
					if (Is(gameSetup, enhanced))
					{
						if (gameSetup.Starter.EndsWith(".exe"))
						{
							return text3;
						}
						if (text2 == "")
						{
							text2 = text3;
						}
					}
				}
			}
		}
		return text2;
	}

	private static string[] Folders(string dir)
	{
		try
		{
			return (!Directory.Exists(dir)) ? new string[0] : (from x in Directory.GetDirectories(dir)
				where Regex.IsMatch(Path.GetFileName(x), "gta|grand ?theft", RegexOptions.IgnoreCase)
				orderby (!Regex.IsMatch(x, "legacy|enhanced", RegexOptions.IgnoreCase)) ? 1 : 0, x
				select x).ToArray();
		}
		catch (Exception)
		{
			return new string[0];
		}
	}

	public void Prepare(Mode m, string ip, int port, string name, string password = "", int mission = 0)
	{
		if (!HasGame)
		{
			throw new InvalidOperationException("Oyun klasörü bulunamadı. Ayarlardan seç.");
		}
		if (IsRunning())
		{
			throw new InvalidOperationException("GTA V zaten açık. Önce oyunu kapat.");
		}
		if (m != Mode.Lan && File.Exists(P("scripts_lan\\PoyrazLan.ini")))
		{
			File.Delete(P("scripts_lan\\PoyrazLan.ini"));
		}
		if (m == Mode.Story)
		{
			SetLoader(on: false);
			return;
		}
		if (!HasHook || !HasDotNet)
		{
			throw new InvalidOperationException(Title + " klasöründe " + ((!HasHook) ? ("ScriptHookV.dll veya " + LoaderName) : "ScriptHookVDotNet") + " eksik.");
		}
		if (Enhanced && !DotNetOk)
		{
			throw new InvalidOperationException("Enhanced için ScriptHookVDotNet en az " + DotNetMin + " olmalı, kurulu olan " + DotNetVersion + ".");
		}
		if (m == Mode.Lan)
		{
			InstallMod();
			File.WriteAllLines(P("scripts_lan\\PoyrazLan.ini"), new string[5]
			{
				"ip=" + ip,
				"port=" + port,
				"name=" + name,
				"pass=" + password,
				"gorev=" + mission
			}, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		SetScripts((m == Mode.Lan) ? "scripts_lan" : "scripts");
		SetLoader(on: true);
	}

	public string Start(Mode m, string f = null)
	{
		if (f == null)
		{
			f = Starter;
		}
		if (f == "")
		{
			throw new InvalidOperationException("PlayGTAV.exe, GTAVLauncher.exe veya PlayGTAV.bat bulunamadı.");
		}
		string arguments = ((m == Mode.Story || (f.EndsWith(".bat") && File.ReadAllText(P(f)).IndexOf("-nobattleye", StringComparison.OrdinalIgnoreCase) >= 0)) ? "" : "-nobattleye");
		Process.Start(new ProcessStartInfo(P(f), arguments)
		{
			WorkingDirectory = Dir,
			UseShellExecute = true,
			WindowStyle = (f.EndsWith(".bat") ? ProcessWindowStyle.Minimized : ProcessWindowStyle.Normal)
		});
		return f;
	}

	private void InstallMod()
	{
		Directory.CreateDirectory(P("scripts_lan"));
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("PoyrazLan.dll");
		using FileStream destination = File.Create(P("scripts_lan\\PoyrazLan.dll"));
		stream.CopyTo(destination);
	}

	private void SetLoader(bool on)
	{
		string[] loaders = Loaders;
		foreach (string f in loaders)
		{
			string text = P(f);
			string text2 = text + ".poyraz-kapali";
			if (on && !File.Exists(text) && File.Exists(text2))
			{
				File.Move(text2, text);
			}
			if (!on && IsLoader(f))
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				File.Move(text, text2);
			}
		}
	}

	private void SetScripts(string folder)
	{
		string text = P("ScriptHookVDotNet.ini");
		string text2 = "ScriptsLocation=\"" + folder + "\"";
		if (!File.Exists(text))
		{
			File.WriteAllText(text, text2 + "\r\n");
			return;
		}
		string text3 = File.ReadAllText(text);
		string text4 = text + ".poyraz-yedek";
		if (!File.Exists(text4))
		{
			File.Copy(text, text4);
		}
		Regex regex = new Regex("^[ \\t]*ScriptsLocation[ \\t]*=[^\\r\\n]*", RegexOptions.Multiline);
		text3 = (regex.IsMatch(text3) ? regex.Replace(text3, text2, 1) : (text3.TrimEnd() + "\r\n" + text2 + "\r\n"));
		text3 = Regex.Replace(text3, "^([ \\t]*WarnOfDeprecatedScriptsWithTicker[ \\t]*=[ \\t]*)true", "${1}false", RegexOptions.IgnoreCase | RegexOptions.Multiline);
		File.WriteAllText(text, text3);
	}
}
