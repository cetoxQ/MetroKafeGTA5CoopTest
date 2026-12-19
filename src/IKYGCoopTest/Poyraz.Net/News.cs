using System;
using System.Collections.Generic;

namespace Poyraz.Net;

public static class News
{
	public const byte Shells = 1;

	public const byte Hunters = 2;

	public const byte Sniper = 3;

	public const byte Bomber = 4;

	public const byte Crate = 5;

	public const byte Heavy = 6;

	public const byte Air = 7;

	public const byte Side = 8;

	public const byte SideWon = 9;

	public const byte SideLost = 10;

	public const byte RunnerMine = 11;

	public const byte Camp = 12;

	public const byte PreyWon = 13;

	public const byte Flak = 14;

	public const byte Again = 15;

	public static readonly string[] Text = new string[16]
	{
		"", "GOKTEN CELIK YAGIYOR! Kirmizidan cik", "AYNADA FARLAR VAR: pesinizdeler!", "CATIDA BIRI VAR! Kirmizi cizgiyi takip et", "CANLI BOMBA GELIYOR! Surucuyu uzaktan vur", "VEX PAKET ATTI: yesil isiga kos", "JUGGERNAUT! Tek basina yenemezsin", "PERVANE SESI! Havaya bak", "BAHIS ACILDI: sure bitmeden dusman indir", "BAHSI KAZANDINIZ: +1 can, odul artti",
		"Bahis yandi", "YOLA MAYIN ATIYOR! Izinden surme", "SIPERINI BULDULAR! Yer degistir", "AV BITTI, SAG KALDIN: +1 can", "UCAKSAVAR ATESI! Yon degistir", "IKINCI SANS: arac geri geldi, 2 can gitti"
	};

	public static List<V3> Mines(Mission m, V3[] route, byte run, int level)
	{
		List<V3> list = new List<V3>();
		Random random = new Random(run * 31 + m.Id);
		if (!m.Free)
		{
			for (int i = 2; i < route.Length - 1; i++)
			{
				if (!(Math.Abs(route[i].X - route[0].X) + Math.Abs(route[i].Y - route[0].Y) < 100f))
				{
					for (int j = 0; j <= level; j++)
					{
						double num = random.NextDouble() * Math.PI * 2.0;
						double num2 = 2.5 + random.NextDouble() * 4.5;
						list.Add(new V3(route[i].X + (float)(Math.Cos(num) * num2), route[i].Y + (float)(Math.Sin(num) * num2), route[i].Z));
					}
				}
			}
			return list;
		}
		for (int k = 1; k < route.Length; k++)
		{
			V3 v = route[k - 1];
			V3 v2 = route[k];
			float num3 = v2.X - v.X;
			float num4 = v2.Y - v.Y;
			float num5 = (float)Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 < 150f)
			{
				continue;
			}
			float num6 = num4 / num5;
			float num7 = (0f - num3) / num5;
			float[] array = new float[2] { 0.35f, 0.65f };
			foreach (float num8 in array)
			{
				if (k != 1 || !(num8 < 0.5f))
				{
					for (int n = 0; n < 4 + level; n++)
					{
						float num9 = ((float)n - (float)(3 + level) / 2f) * (float)(m.Air ? 34 : 24) + (float)(random.NextDouble() * 10.0 - 5.0);
						float num10 = (m.Air ? ((float)(random.NextDouble() * 36.0 - 12.0)) : 0f);
						list.Add(new V3(v.X + num3 * num8 + num6 * num9, v.Y + num4 * num8 + num7 * num9, v.Z + (v2.Z - v.Z) * num8 + num10));
					}
				}
			}
		}
		return list;
	}
}
