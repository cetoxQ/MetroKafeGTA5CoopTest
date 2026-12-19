using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Poyraz.Net;

public class GangBook
{
	private readonly string _file;

	private readonly Dictionary<string, string> _d = new Dictionary<string, string>();

	public long Money
	{
		get
		{
			if (!long.TryParse(Get("kasa"), out var result))
			{
				return 0L;
			}
			return result;
		}
	}

	public GangBook(string file)
	{
		_file = file;
		try
		{
			if (!File.Exists(file))
			{
				return;
			}
			string[] array = File.ReadAllLines(file);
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
		catch (UnauthorizedAccessException)
		{
		}
	}

	private string Get(string k)
	{
		if (!_d.TryGetValue(k, out var value))
		{
			return "";
		}
		return value;
	}

	private static int Key(MissionState s)
	{
		return s.Mission + s.Level * 1000;
	}

	public int Medal(int mission)
	{
		if (!int.TryParse(Get("madalya" + mission), out var result))
		{
			return 0;
		}
		return result;
	}

	public bool Done(int mission)
	{
		return Get("bitti" + mission) == "1";
	}

	public int Best(int mission)
	{
		if (!int.TryParse(Get("rekor" + mission), out var result))
		{
			return 0;
		}
		return result;
	}

	public string BestName(int mission)
	{
		return Get("rekortmen" + mission);
	}

	public bool Add(MissionState s, Func<byte, string> name)
	{
		Mission def = s.Def;
		if (def == null || s.Phase != Phase.Won)
		{
			return false;
		}
		_d["kasa"] = (Money + s.Reward).ToString();
		_d["bitti" + s.Mission] = "1";
		if (s.Medal > Medal(Key(s)))
		{
			_d["madalya" + Key(s)] = s.Medal.ToString();
		}
		int num = 0;
		string s2 = "";
		bool result = false;
		bool flag = s.Mission == 9;
		if (def.IsRace)
		{
			Racer racer = s.Racers.FirstOrDefault((Racer x) => x.Id < 201 && x.Ms > 0);
			if (racer != null)
			{
				num = racer.Ms;
				s2 = name(racer.Id);
			}
		}
		else if (flag)
		{
			num = s.Wave;
			s2 = string.Join(", ", s.Kills.Select((KeyValuePair<byte, ushort> k) => name(k.Key)));
		}
		else
		{
			num = s.Ms;
			s2 = "ekip";
		}
		int num2 = Best(Key(s));
		if (num > 0 && (num2 == 0 || (flag ? (num > num2) : (num < num2))))
		{
			_d["rekor" + Key(s)] = num.ToString();
			_d["rekortmen" + Key(s)] = Proto.Clean(s2, 40);
			result = true;
		}
		try
		{
			File.WriteAllLines(_file, _d.Select((KeyValuePair<string, string> x) => x.Key + "=" + x.Value).ToArray());
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return result;
	}

	public static string Time(int ms)
	{
		return ms / 60000 + ":" + (ms / 1000 % 60).ToString("00") + "." + ms / 100 % 10;
	}
}
