using System;
using System.Collections.Generic;
using System.Linq;

namespace Poyraz.Net;

public static class StartSpots
{
	public class Spot
	{
		public string Name;

		public V3 At;
	}

	public enum Go
	{
		Spot,
		Wait,
		Host
	}

	public static readonly Spot[] All = new Spot[20]
	{
		S("Legion Meydani", 152f, -1030f, 29.3f),
		S("Vespucci", -1215f, -890f, 13f),
		S("Del Perro", -1400f, -560f, 30.5f),
		S("Rockford Hills", -660f, -240f, 37f),
		S("Vinewood", 385f, 310f, 103f),
		S("Grove Street", 101f, -1940f, 20.8f),
		S("Los Santos Limani", 1100f, -3100f, 5.9f),
		S("Havaalani", -1030f, -2730f, 13.8f),
		S("Galileo Gozlemevi", -410f, 1180f, 325.6f),
		S("Uzum Baglari", -1850f, 1980f, 137f),
		S("Harmony", 1175f, 2640f, 37.8f),
		S("Sandy Shores", 1950f, 3760f, 32.2f),
		S("Grapeseed", 1700f, 4940f, 42f),
		S("Paleto Bay", -90f, 6430f, 31.5f),
		S("Kereste Fabrikasi", -550f, 5310f, 74f),
		S("Chumash", -3230f, 980f, 12.6f),
		S("Banham Canyon", -2990f, 390f, 14.8f),
		S("Route 68", -2555f, 2334f, 33f),
		S("Senora Otoyolu", 2678f, 3270f, 55f),
		S("Pacific Bluffs", -2070f, -340f, 13f)
	};

	private static Spot S(string name, float x, float y, float z)
	{
		return new Spot
		{
			Name = name,
			At = new V3(x, y, z)
		};
	}

	public static Spot For(Mission m)
	{
		if (m.Water)
		{
			return new Spot
			{
				Name = m.Title,
				At = new V3(-2070f, -340f, 13f)
			};
		}
		bool flag = m.Start.X < -900f && m.Start.Y < -2800f;
		return new Spot
		{
			Name = m.Title,
			At = (flag ? new V3(-1030f, -2730f, 13.8f) : m.Start)
		};
	}

	public static Go Crew(V3 spot, bool iAmHost, bool hostSeen, V3 host, long now, ref long away)
	{
		double num = host.X - spot.X;
		double num2 = host.Y - spot.Y;
		if (iAmHost || !hostSeen || num * num + num2 * num2 < 90000.0)
		{
			away = 0L;
			return Go.Spot;
		}
		if (away == 0L)
		{
			away = Math.Max(1L, now);
		}
		if (now - away >= 15000)
		{
			return Go.Host;
		}
		return Go.Wait;
	}

	public static int Pick(List<int> used, Random rnd)
	{
		used.RemoveAll((int i) => i < 0 || i >= All.Length);
		List<int> list = Enumerable.Range(0, All.Length).Except(used).ToList();
		if (list.Count == 0)
		{
			int last = used[used.Count - 1];
			used.Clear();
			list = (from i in Enumerable.Range(0, All.Length)
				where i != last
				select i).ToList();
		}
		int num = list[rnd.Next(list.Count)];
		used.Add(num);
		return num;
	}
}
