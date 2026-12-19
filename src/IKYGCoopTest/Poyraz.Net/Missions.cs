using System;
using System.Linq;

namespace Poyraz.Net;

public static class Missions
{
	public static readonly Mission[] All = Operations.All;

	public static readonly string[] Levels = new string[3] { "NORMAL", "ZOR", "EFSANE" };

	public static Mission Get(int id)
	{
		return All.FirstOrDefault((Mission m) => m.Id == id);
	}

	public static string Reason(Why w)
	{
		return w switch
		{
			Why.Lives => "Ekibin cani bitti", 
			Why.CarLost => "Arac parcalandi", 
			Why.TimeUp => "Sure doldu", 
			Why.RivalWon => "Rakipler kazandi", 
			Why.Blast => "Bomba patladi", 
			Why.Escaped => "Hedef elinizden kacti", 
			Why.Hostage => "Rehineye yetisilemedi", 
			Why.Cancelled => "Gorev iptal edildi", 
			_ => "", 
		};
	}

	public static string Bad(Why w)
	{
		return w switch
		{
			Why.Lives => "Ekip dagildi. Sag kalanlari ben topladim, yaralar sarilsin, hesabi sonra goruruz.", 
			Why.CarLost => "Aracla birlikte is de yandi. Kane bu gece rahat uyuyacak. Yarin uyumayacak.", 
			Why.TimeUp => "Gec kaldik, kus uctu. Ama nereye konacagini biliyorum. Tekrar deneriz.", 
			Why.Blast => "Patlamayi buradan duydum. Yasiyorsaniz ses verin, bastan aliyoruz.", 
			Why.Escaped => "Kacti ve simdi herkese anlatiyor. Bir dahaki sefere dibinden ayrilmayin.", 
			Why.Hostage => "Vakit doldu, rehineyi baska yere goturduler. Izini surmeye devam ediyorum.", 
			_ => "", 
		};
	}

	public static V3 Fall(V3 pos, V3 vel, float ground, out float seconds)
	{
		seconds = Math.Max(0.6f, Math.Min(5f, (float)Math.Sqrt(Math.Max(0f, pos.Z - ground) / 10f)));
		return new V3(pos.X + vel.X * seconds, pos.Y + vel.Y * seconds, ground);
	}
}
