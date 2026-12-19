using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Poyraz.Launcher;

public class Settings
{
	private readonly Dictionary<string, string> _d = new Dictionary<string, string>();

	private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PoyrazLauncher", "ayarlar.ini");

	public string this[string k]
	{
		get
		{
			if (!_d.TryGetValue(k, out var value))
			{
				return "";
			}
			return value;
		}
		set
		{
			_d[k] = value;
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllLines(FilePath, _d.Select((KeyValuePair<string, string> x) => x.Key + "=" + x.Value).ToArray());
			}
			catch (IOException)
			{
			}
		}
	}

	public Settings()
	{
		try
		{
			string[] array = File.ReadAllLines(FilePath);
			foreach (string text in array)
			{
				int num = text.IndexOf('=');
				if (num > 0)
				{
					_d[text.Substring(0, num)] = text.Substring(num + 1);
				}
			}
		}
		catch (IOException)
		{
		}
	}
}
