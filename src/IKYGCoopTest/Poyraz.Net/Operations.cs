using System;
using System.Linq;

namespace Poyraz.Net;

internal static class Operations
{
	private static readonly V3 Port = P(1200f, -3100f, 5.9f);

	private static readonly V3 Farm = P(2450f, 4950f, 45f);

	private static readonly V3 Grapeseed = P(1700f, 4940f, 42f);

	private static readonly V3 Harmony = P(1175f, 2655f, 37.8f);

	private static readonly V3 Airfield = P(1730f, 3290f, 41.1f);

	private static readonly V3 Sandy = P(1960f, 3760f, 32.2f);

	private static readonly V3 Sawmill = P(-550f, 5310f, 74f);

	private static readonly V3 Paleto = P(-110f, 6440f, 31.5f);

	private static readonly V3 Galileo = P(-410f, 1180f, 325.6f);

	private static readonly V3 Runway = P(-1336f, -3044f, 13.9f);

	private static readonly V3 Helipad = P(-1145f, -2864f, 13.9f);

	private static readonly V3 Bank = P(250f, 200f, 105f);

	private static readonly V3 Grove = P(101f, -1940f, 20.8f);

	private static readonly V3 Jewel = P(-629f, -239f, 38f);

	private static readonly V3 Hospital = P(295f, -1447f, 29.9f);

	private static readonly V3[] NightCity = new V3[11]
	{
		P(-1400f, -560f, 30.5f),
		P(-660f, -240f, 37f),
		P(-375f, -110f, 38.7f),
		P(228f, 205f, 105.5f),
		P(385f, 310f, 103f),
		P(318f, -265f, 54f),
		P(285f, -600f, 43f),
		P(152f, -1030f, 29.3f),
		P(-690f, -935f, 19f),
		P(-1215f, -890f, 13f),
		P(-1400f, -560f, 30.5f)
	};

	private static readonly V3[] Trucks = new V3[7]
	{
		P(-690f, -935f, 19f),
		P(152f, -1030f, 29.3f),
		P(285f, -600f, 43f),
		P(318f, -265f, 54f),
		P(-375f, -110f, 38.7f),
		P(-660f, -240f, 37f),
		P(-1400f, -560f, 30.5f)
	};

	private static readonly V3[] BigRally = new V3[8]
	{
		P(1950f, 3760f, 32.2f),
		P(1700f, 4940f, 42f),
		P(-90f, 6430f, 31.5f),
		P(-2555f, 2334f, 33f),
		P(-3230f, 980f, 12.6f),
		P(-2990f, 390f, 14.8f),
		P(-2070f, -340f, 13f),
		P(-1400f, -560f, 30.5f)
	};

	private static readonly V3[] Dirt = new V3[7]
	{
		P(263f, 2600f, 44.9f),
		P(547f, 2690f, 42f),
		P(1175f, 2655f, 37.8f),
		P(1990f, 3054f, 47f),
		P(2678f, 3270f, 55f),
		P(1950f, 3760f, 32.2f),
		P(1700f, 4940f, 42f)
	};

	private static readonly V3[] Laps = new V3[11]
	{
		P(152f, -1030f, 29.3f),
		P(285f, -600f, 43f),
		P(318f, -265f, 54f),
		P(-375f, -110f, 38.7f),
		P(-690f, -935f, 19f),
		P(152f, -1030f, 29.3f),
		P(285f, -600f, 43f),
		P(318f, -265f, 54f),
		P(-375f, -110f, 38.7f),
		P(-690f, -935f, 19f),
		P(152f, -1030f, 29.3f)
	};

	private static readonly V3[] Sea = new V3[9]
	{
		P(-2200f, -1000f, 0f),
		P(-2600f, -600f, 0f),
		P(-3100f, -200f, 0f),
		P(-3500f, 300f, 0f),
		P(-3750f, 900f, 0f),
		P(-4000f, 400f, 0f),
		P(-3500f, -400f, 0f),
		P(-2900f, -900f, 0f),
		P(-2300f, -1200f, 0f)
	};

	private static readonly V3[] Sky = new V3[11]
	{
		P(-1336f, -3044f, 13.9f),
		P(-1000f, -2300f, 150f),
		P(-300f, -1400f, 220f),
		P(-75f, -818f, 390f),
		P(300f, 0f, 280f),
		P(720f, 1200f, 450f),
		P(-430f, 1130f, 430f),
		P(-1300f, 400f, 250f),
		P(-1850f, -1240f, 90f),
		P(-1700f, -2300f, 120f),
		P(-1336f, -3044f, 70f)
	};

	private static readonly byte[] Order = new byte[21]
	{
		10, 11, 22, 23, 29, 13, 28, 12, 27, 24,
		14, 15, 16, 17, 18, 19, 20, 21, 25, 26,
		9
	};

	private static readonly Mission[] Raw = new Mission[21]
	{
		new Mission
		{
			Id = 29,
			Group = 0,
			Story = true,
			Title = "ADAM KACIRMA",
			Info = "Kane'in muhasebecisini kacir, konustur, kasayi bas",
			Reward = 190000,
			Start = P(-1850f, 1980f, 137f),
			StartRoad = true,
			CarModel = "granger",
			Gang = "guard",
			Hour = 22,
			Par = 1020,
			Intro = "Kane'in butun parasini tek bir adam biliyor: muhasebecisi. Bu gece bag evinde sarap tadiyor. Yarim kalacak.",
			Outro = "Kasa bos, muhasebeci yeni kimligiyle tropik bir adada. Kane parasiz, yani artik ofkeli. Guzel, ofkeli adam hata yapar.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Quiet = true,
					Scene = true,
					Guest = "a_m_y_business_02",
					At = P(-1887f, 2050f, 140.9f),
					Foes = 6,
					PerPlayer = 2,
					MidFoes = 6,
					Level = 1,
					Text = "Bag evinin korumalarini SESSIZCE indir",
					Captain = "Muhasebeci bize CANLI lazim. Korumalari ise kimse sormadi.",
					Lines = new string[2] { "Nyx: Takim elbiseli, titreyen adam. Karistirmaniz zor.", "Nyx: Alarm calarsa ikinci ekip iki dakika degil, yirmi saniye uzakta." }
				},
				new Step
				{
					Kind = StepKind.Points,
					Guest = "a_m_y_business_02",
					Points = new V3[1] { P(-1887f, 2050f, 140.9f) },
					At = P(-1887f, 2050f, 140.9f),
					Seconds = 7,
					Radius = 5f,
					Text = "Muhasebeciyi bagla",
					Captain = "Ellerini baglayin, gozlugunu kirmayin. Rakam okuyacak daha.",
					Lines = new string[1] { "Boone: Sakin ol dostum, bu sadece bir is gorusmesi." }
				},
				new Step
				{
					Kind = StepKind.Car,
					Guest = "a_m_y_business_02",
					Model = "granger",
					At = Harmony,
					Road = true,
					Radius = 25f,
					Count = 6,
					Every = 26,
					Air = 2,
					Foes = 3,
					Level = 2,
					Text = "Muhasebeciyi sorgu yerine gotur",
					Captain = "Araca bindirdim. Harmony'deki istasyona surun. Kane onu geri isteyecek.",
					Lines = new string[2] { "Nyx: Telefonunda takip cihazi varmis. Vardi. Artik yok.", "Nyx: Gec kaldim, konumu coktan gitmis. Arkaniza bakin!" }
				},
				new Step
				{
					Kind = StepKind.Waves,
					Guest = "a_m_y_business_02",
					At = Harmony,
					Road = true,
					Count = 2,
					Foes = 6,
					PerPlayer = 2,
					Level = 2,
					Text = "Sorgu bitene kadar istasyonu tut",
					Captain = "Vex konusuyor, siz kapiyi tutun. Adam yarisina kadar geldi.",
					Lines = new string[2] { "Vex: Sana bir sayi soracagim. Yanlis sayi, yanlis parmak.", "Nyx: Konusuyor! Kasa kucuk havaalanindaymis!" }
				},
				new Step
				{
					Kind = StepKind.Rob,
					At = Airfield,
					Radius = 10f,
					Seconds = 35,
					MidFoes = 9,
					Level = 2,
					Text = "BASKIN: Kane'in gizli kasasini bosalt",
					Captain = "Adres dogru cikti. Kucuk havaalani, hangarin onu. Kane ogrenmeden basin!",
					Lines = new string[2] { "Nyx: Sifre karisinin dogum gunuymus. Ikinci karisinin.", "Boone: Toz bulutu goruyorum. Cok buyuk bir toz bulutu." },
					Stars = 3
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Kasa bizde. Simdi bu geceyi hic yasanmamis yapin."
				}
			}
		},
		new Mission
		{
			Id = 28,
			Group = 0,
			Story = true,
			Title = "FIDYE",
			Info = "Nyx kacirildi: parayi gotur, tuzagi boz, onu geri al",
			Reward = 210000,
			Start = P(-1215f, -890f, 13f),
			StartRoad = true,
			CarModel = "baller",
			Gang = "merc",
			Hour = 23,
			Par = 1080,
			Weather = "RAIN",
			Intro = "Nyx hatta degil. Kane aradi. Iki milyon istiyor, yoksa onu bir daha gormeyecegiz. Cantayi hazirladim. Icindekiler para degil.",
			Outro = "Nyx masasina dondu, ilk isi kahveye laf etmek oldu. Fidyeyi odemedik, hesabi Kane odedi.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.GoTo,
					Scene = true,
					At = Galileo,
					Radius = 25f,
					Text = "Fidye cantasini gozlemevine gotur",
					Captain = "Bulusma yeri gozlemevi. Gec kalmayin, polis getirmeyin dediler. Biz zaten polis sevmeyiz.",
					Lines = new string[2] { "Kane: Iki milyon. Bir dakika gecikirseniz parmak sayisindan duseriz.", "Boone: Nyx olmadan telsiz cok sessiz. Sevmedim bunu." }
				},
				new Step
				{
					Kind = StepKind.Rob,
					At = Galileo,
					Radius = 9f,
					Seconds = 30,
					MidFoes = 9,
					Level = 2,
					Text = "Cantayi birak, isareti bekle",
					Captain = "Cantayi ortaya koyun ve bekleyin. Gozunuz catilarda olsun.",
					Lines = new string[2] { "Rook: Yukaridan bakiyorum. Burada fazla kipirdayan agac var.", "Vex: TUZAK! Bizi bekliyorlarmis. Cantanin basindan ayrilmayin!" }
				},
				new Step
				{
					Kind = StepKind.Chase,
					Model = "schafter2",
					Level = 2,
					Count = 2,
					Foes = 3,
					Text = "Araciyi yakala, yeri o biliyor",
					Captain = "Araci cantayi kapti, kaciyor! Canta takipte, ama biz daha hizliyiz.",
					Lines = new string[2] { "Vex: Cantada para yok, verici var. Nereye giderse gorurum.", "Rook: Durdurun, telefonunda konum vardir." }
				},
				new Step
				{
					Kind = StepKind.Kill,
					Guest = "a_f_y_hipster_02",
					Scene = true,
					At = Sawmill,
					Foes = 8,
					PerPlayer = 2,
					Level = 2,
					Boss = true,
					Seconds = 600,
					Text = "Sure dolmadan Nyx'in basindakileri indir",
					Captain = "Telefondan cikti: Nyx kereste ussunde. On dakika sonra onu tasiyacaklar. SURUN!",
					Lines = new string[2] { "Kane: Vericiyi buldum. Zekice. Arkadasiniz bunun bedelini odeyecek.", "Boone: Bir daha kahvesine tuz atmayacagim, yeter ki yasasin." }
				},
				new Step
				{
					Kind = StepKind.Points,
					Guest = "a_f_y_hipster_02",
					Points = new V3[1] { Sawmill },
					At = Sawmill,
					Seconds = 6,
					Radius = 5f,
					MidFoes = 6,
					Level = 2,
					Text = "Nyx'in iplerini coz",
					Captain = "Yasiyor! Iplerini kesin, cabuk. Yeni farlar geliyor.",
					Lines = new string[1] { "Nyx: Nerede kaldiniz? Uc bolum dizi biriktirdim kafamda." }
				},
				new Step
				{
					Kind = StepKind.Car,
					Guest = "a_f_y_hipster_02",
					Model = "kuruma2",
					At = Sandy,
					Road = true,
					Radius = 25f,
					Count = 6,
					Every = 24,
					Air = 2,
					Foes = 3,
					Level = 3,
					Text = "Nyx'i guvenli eve gotur",
					Captain = "Zirhli araba kapida. Nyx arkada. Cizik bile istemiyorum, arabayi demiyorum.",
					Lines = new string[3] { "Nyx: Laptop var mi? Yok mu? Amatorler.", "Nyx: Orada otururken Kane'in butun filosunu duydum. Ucaklari var. Cok ucagi.", "Boone: Tekrar hos geldin, cadi." }
				}
			}
		},
		new Mission
		{
			Id = 27,
			Group = 0,
			Story = true,
			Title = "CELIK YAGMUR",
			Info = "Kargo ucagini kacir, dort depoyu bombala, piste in",
			Reward = 240000,
			Start = Helipad,
			CarModel = "mesa3",
			Gang = "merc",
			Hour = 5,
			Par = 1080,
			Intro = "Kane'in bombalari bu sabah bir Titan'a yuklendi. Ucagi biz alacagiz ve bombalari adresine teslim edecegiz: onun depolarina.",
			Outro = "Dort depo, dort krater, bir bedava ucak. Rook agliyor. Mutluluktan.",
			Steps = new Step[5]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Quiet = true,
					Scene = true,
					At = P(-1700f, -2940f, 13.9f),
					Foes = 7,
					PerPlayer = 2,
					MidFoes = 7,
					Level = 2,
					Text = "Pist nobetcilerini SESSIZCE indir",
					Captain = "Titan pist basinda, deposu dolu. Tek kursun deligi bile istemiyorum.",
					Lines = new string[2] { "Rook: O ucak yerde kamyon, havada balina. Nazik olun.", "Nyx: Kuleye tatbikat dedim. Inanmak istediler." }
				},
				new Step
				{
					Kind = StepKind.Bomb,
					Scene = true,
					Model = "titan",
					CarAt = P(-1760f, -2900f, 13.9f),
					Raw = true,
					CarHeading = 240f,
					Points = new V3[4]
					{
						P(2750f, 1500f, 24.5f),
						P(2950f, 2760f, 43f),
						P(2403f, 3080f, 48f),
						P(2450f, 4950f, 45f)
					},
					Radius = 45f,
					Count = 3,
					Every = 40,
					Air = 3,
					AirOnly = true,
					Foes = 2,
					Level = 1,
					Text = "Depolari bombala: halka hedefe gelince [E]",
					Captain = "Ucagi KACIRIN! Biri pilot, digerleri bombaci. Herkes E ile bomba birakabilir.",
					Lines = new string[3] { "Rook: Tam gaz, pist bitene kadar burnu kaldirma.", "Rook: Yerdeki halka bombanin dusecegi yer. Yesil olunca birak.", "Nyx: Dort depo: santral, tas ocagi, hurdalik, ciftlik. Yuz metrenin altina inmeyin, kendi bombaniz sizi sever." }
				},
				new Step
				{
					Kind = StepKind.Car,
					At = P(1391f, 3162f, 40.4f),
					Radius = 340f,
					Land = true,
					Text = "Sandy pistine IN ve DUR",
					Captain = "Hepsi yaniyor! Simdi ucagi Sandy pistine indirin. Tekerlekler asagi, tercihen ucak ustte.",
					Lines = new string[2] { "Rook: Hizi kes, pistin basina alcal, degince frene bas.", "Boone: Gozlerimi kapattim. Bitince soyleyin." }
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Airfield,
					Foes = 8,
					PerPlayer = 3,
					Level = 3,
					Boss = true,
					Text = "Kane'in hava komutanini bitir",
					Captain = "Filosunu yaktiginiz adam piste geldi. Cok ama cok kizgin.",
					Lines = new string[1] { "Nyx: Zirhli olan komutan. O dusunce digerleri dagilir." }
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Sandy,
					Road = true,
					Radius = 25f,
					Text = "Sandy'de Vex'le bulus",
					Captain = "Ucagi Rook'a birakin, Sandy'ye gelin. Kane'in elinde tek kale kaldi: havaalani."
				}
			}
		},
		new Mission
		{
			Id = 10,
			Group = 0,
			Story = true,
			Title = "KARA LIMAN",
			Info = "Sessiz siz, limani havaya ucur, kasiyeri yakala",
			Reward = 120000,
			Start = P(1100f, -3100f, 5.9f),
			CarModel = "kuruma",
			Gang = "merc",
			Hour = 23,
			Par = 720,
			Intro = "Ben Vex. Yuzumu gormeyeceksiniz, sadece hesabiniza yatan parayi. Kane'in silahlari bu gece limanda. Sabaha kadar kul olsunlar.",
			Outro = "Iskele yaniyor, Kane telefonda bagiriyor. Dinlemesi bile keyifli.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Quiet = true,
					Scene = true,
					At = Port,
					Foes = 6,
					PerPlayer = 2,
					MidFoes = 5,
					Level = 1,
					Text = "Nobetcileri SESSIZCE indir",
					Captain = "Susturucu takili. Bir ceset gorurlerse ya da seni secerlerse butun liman uyanir.",
					Lines = new string[3] { "Nyx: Kameralarda dunku goruntu donuyor. Bugunluk hayaletsiniz.", "Vex: Ucuncuye kadar say, ayni anda tetige bas.", "Nyx: Birinin telsizi sustu mu digerleri bakmaya gelir. Cesetleri kalabaliga birakma." }
				},
				new Step
				{
					Kind = StepKind.Points,
					Points = new V3[3]
					{
						P(1200f, -3100f, 5.9f),
						P(1140f, -3070f, 5.9f),
						P(1160f, -3140f, 5.9f)
					},
					At = Port,
					Seconds = 8,
					Radius = 4f,
					MidFoes = 4,
					Level = 1,
					Text = "Uc patlayiciyi kur (dagilin)",
					Captain = "Uc konteyner, uc kirmizi isik. Dagilirsaniz uc kat hizli.",
					Lines = new string[2] { "Nyx: Fitil sekiz saniye ister. Elin titremesin.", "Nyx: Kapidan farlar giriyor. Sanirim davetsizler." }
				},
				new Step
				{
					Kind = StepKind.Escape,
					At = Port,
					Radius = 150f,
					Seconds = 50,
					Text = "PATLAMADAN KAC!",
					Captain = "Sayac isliyor. Arkana bakma, KOS!"
				},
				new Step
				{
					Kind = StepKind.Chase,
					Model = "schafter2",
					Level = 2,
					Count = 2,
					Foes = 2,
					Text = "Kane'in kasiyerini durdur",
					Captain = "Kasiyer defterle kaciyor! O defterde Kane'in butun borclari var.",
					Lines = new string[2] { "Nyx: Koruma arabalari da donuyor, uzerinize geliyorlar.", "Vex: Dort yuz metre acarsa onu bir daha kimse bulamaz." },
					Stars = 3
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Patlamayi sehrin yarisi gordu, diger yarisi ihbar etti. Kaybolun."
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Grove,
					Road = true,
					Radius = 18f,
					Text = "Defteri Grove Street'e getir",
					Captain = "Defteri Grove'a getirin. Ilk sayfadaki ismi merak ediyorum.",
					Lines = new string[1] { "Vex: Ilk sayfa Boone'un kamyonu. Demek sirada o var." }
				}
			}
		},
		new Mission
		{
			Id = 11,
			Group = 0,
			Story = true,
			Title = "CEHENNEM YOLU",
			Info = "Kamyonu kurtar, kavurucu yolda canli tut",
			Reward = 140000,
			Start = Farm,
			CarModel = "dubsta",
			Gang = "lost",
			Hour = 17,
			Par = 900,
			Intro = "The Lost, Boone'un kamyonuna el koymus. Icindeki yuk benim, kamyon Boone'un, motorcular ise sizin.",
			Outro = "Boone kamyonu optu. Evet, gercekten optu. Para hesabinizda.",
			Steps = new Step[4]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Scene = true,
					At = Farm,
					Foes = 7,
					PerPlayer = 3,
					Level = 1,
					Text = "Ciftligi The Lost'tan temizle",
					Captain = "Iki koldan girin. Ayni kapidan giren ayni tabutta cikar.",
					Lines = new string[2] { "Boone: Kamyonuma bir cizik atsinlar, yemin ederim...", "Nyx: Boone, nefes al." }
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Grapeseed,
					Road = true,
					Radius = 22f,
					Text = "Ekipce kamyonun yanina git",
					Captain = "Boone kamyonu Grapeseed'e kacirdi. Yanina gidin, bekletmeyi sevmez."
				},
				new Step
				{
					Kind = StepKind.Car,
					Auto = true,
					Model = "mule",
					CarAt = Grapeseed,
					At = Harmony,
					Road = true,
					Radius = 25f,
					Count = 7,
					Every = 28,
					Air = 2,
					Foes = 3,
					Level = 1,
					Text = "Boone'un kamyonunu koru",
					Captain = "Boone gaza basti. Yanindan ayrilirsaniz durur, o biraz... hassas.",
					Lines = new string[4] { "Boone: Aynada dort far goruyorum. Bizden kimse gelmiyordu, degil mi?", "Vex: Gelmiyordu.", "Boone: Harika. Cok harika. ATES EDIN!", "Nyx: Havada da biri var. Pervane sesi size yaklasiyor." }
				},
				new Step
				{
					Kind = StepKind.Waves,
					At = Harmony,
					Road = true,
					Count = 2,
					Foes = 5,
					PerPlayer = 2,
					Level = 2,
					Text = "Yuk inerken istasyonu savun",
					Captain = "Yuku indiriyoruz. Iki dakikaya ihtiyacim var, onlar vermek istemiyor."
				}
			}
		},
		new Mission
		{
			Id = 12,
			Group = 0,
			Story = true,
			Title = "CALINTI KANATLAR",
			Info = "Savas helikopterini cal, kereste ussunu erit",
			Reward = 160000,
			Start = P(1730f, 3230f, 41.1f),
			CarModel = "baller",
			Gang = "merc",
			Hour = 6,
			Par = 780,
			Intro = "Rook'un ucacak bir seye ihtiyaci var. Kane'in de fazladan bir savas helikopteri. Iki sorunu tek seferde cozelim.",
			Outro = "Rook helikoptere isim takti bile. Ussun kullerinden bir belge cikti: Kane'in kargo ucagi yarin sabah kalkiyor.",
			Steps = new Step[5]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Scene = true,
					Quiet = true,
					At = Airfield,
					Foes = 6,
					PerPlayer = 2,
					MidFoes = 6,
					Level = 1,
					Text = "Pist nobetcilerini SESSIZCE indir",
					Captain = "Helikopterde tek mermi deligi istemiyorum. Sessiz.",
					Lines = new string[1] { "Rook: O bebek saniyede yirmi mermi atiyor. Yanlis tarafinda durmayin." }
				},
				new Step
				{
					Kind = StepKind.Car,
					Model = "buzzard",
					CarAt = P(1770f, 3240f, 41.5f),
					Raw = true,
					At = Sawmill,
					Radius = 130f,
					Count = 3,
					Every = 30,
					Air = 1,
					AirOnly = true,
					Foes = 2,
					Level = 2,
					Text = "Helikopterle kereste ussune uc",
					Captain = "Biri pilot, biri nisanci. G ile binilir. Havalanin!",
					Lines = new string[3] { "Rook: Burnu hafif one ver, kendisi gider.", "Nyx: Radarda iki nokta. Onlar da silahli.", "Rook: Guzel. Ben de yalniz ucmaktan sikilmistim." }
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Sawmill,
					Foes = 9,
					PerPlayer = 3,
					Level = 2,
					Boss = true,
					Text = "Kereste ussunu temizle",
					Captain = "Altinizda cok kuru odun var. Gerisini hayal gucunuze birakiyorum.",
					Stars = 3
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Serif bolgeyi kapatiyor. Daglarin arasina alcalin."
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Paleto,
					Road = true,
					Radius = 35f,
					Text = "Paleto'da bulus",
					Captain = "Paleto'da bulusalim. Kahveler Rook'tan, o kaybetti."
				}
			}
		},
		new Mission
		{
			Id = 13,
			Group = 0,
			Story = true,
			Title = "OLUM LISTESI",
			Info = "Uc isim, iki kovalamaca, kalkan bir ucak",
			Reward = 170000,
			Start = P(-410f, 1205f, 325.6f),
			CarModel = "schafter2",
			Gang = "guard",
			Hour = 21,
			Par = 840,
			Intro = "Defterden uc isim cikti. Ucu de bu gece sehirden ayrilmak icin bilet almis. Biletler yanacak.",
			Outro = "Uc isim, uc cizgi. Kane'in masasi bos kaldi. Simdi bize dokunmanin bir yolunu arayacak. Telsizleri acik tutun.",
			Steps = new Step[5]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Scene = true,
					At = Galileo,
					Foes = 6,
					PerPlayer = 2,
					Level = 2,
					Boss = true,
					Text = "1. isim: gozlemevindeki general",
					Captain = "Birinci isim yildizlara bakmayi seviyor. Ona yakindan gosterin.",
					Lines = new string[1] { "Nyx: Yelegi tank gibi. Sarjoru sayma, bitene kadar bas." }
				},
				new Step
				{
					Kind = StepKind.Chase,
					Model = "bati",
					Level = 1,
					Text = "2. isim motorla kaciyor",
					Captain = "Ikincisi silah sesini duydu ve duvardan motora atladi. Saygi duydum. Yakalayin.",
					Lines = new string[1] { "Boone: Biri sursun biri sarksin camdan, klasik is." }
				},
				new Step
				{
					Kind = StepKind.Chase,
					Model = "cognoscenti",
					Level = 3,
					Count = 3,
					Foes = 3,
					Text = "3. ismin avukatini durdur",
					Captain = "Avukati zirhli arabada, ucuncunun nerede oldugunu bir tek o biliyor.",
					Stars = 3
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Avukat vuruldu haberi televizyonda. Siz de. Kaybolun."
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Runway,
					Foes = 8,
					PerPlayer = 3,
					Level = 3,
					Boss = true,
					Seconds = 480,
					Text = "3. isim: ucak kalkmadan bitir",
					Captain = "Ucuncu isim pistte, motorlar calisiyor. Sekiz dakikaniz var.",
					Lines = new string[2] { "Nyx: Kuleyi oyaliyorum. Kalkis izni icin ucuncu formu istedim.", "Kane: Sizi gonderen Vex mi? Ona soyleyin, sirada o var." }
				}
			}
		},
		new Mission
		{
			Id = 14,
			Group = 0,
			Story = true,
			Title = "SON VURGUN",
			Info = "Elektrik, kasa, kacis, son hesap: buyuk vurgun",
			Reward = 300000,
			Start = P(228f, 190f, 105.5f),
			StartRoad = true,
			CarModel = "kuruma",
			Gang = "swat",
			Hour = 22,
			Par = 1080,
			Weather = "RAIN",
			Intro = "Yillardir bu geceyi bekliyorum. Sehrin en buyuk kasasi, en kotu havasi ve en iyi ekibi. Bozmayin.",
			Outro = "Kane pistte kaldi, kasasi bizde. Limandaki ilk geceden buraya kadar geldik. Ben Vex. Sizinle calismak bir onurdu. Hikaye bitti, sehir sizin.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.Points,
					Scene = true,
					Together = true,
					Points = new V3[2]
					{
						P(228f, 205f, 105.5f),
						P(385f, 310f, 103f)
					},
					At = Bank,
					Seconds = 10,
					Radius = 7f,
					Text = "Iki panoyu AYNI ANDA kes",
					Captain = "Iki pano, tek kalp atisi. Biri erken keserse alarm calar.",
					Lines = new string[2] { "Nyx: Ikiniz de yerine gecince ben sayarim.", "Nyx: Kipirdama. Cidden, kipirdama." }
				},
				new Step
				{
					Kind = StepKind.Waves,
					At = Bank,
					Road = true,
					Count = 3,
					Foes = 5,
					PerPlayer = 2,
					Level = 2,
					Text = "Kasa delinirken bankayi tut",
					Captain = "Matkap donuyor. NOOSE yolda ve kapiyi calmayacaklar.",
					Lines = new string[3] { "Nyx: Yuzde otuz. Matkap isiniyor.", "Boone: Ben de isiniyorum, acele edin!", "Nyx: Yan sokagi da kullanacaklar, sirtinizi bos birakmayin." }
				},
				new Step
				{
					Kind = StepKind.Car,
					Scene = true,
					Model = "kuruma2",
					CarAt = Bank,
					At = P(-1030f, -2730f, 13.8f),
					Road = true,
					Radius = 25f,
					Count = 7,
					Every = 22,
					Air = 2,
					Foes = 3,
					Level = 2,
					Text = "Zirhli arabayla havaalanina kac",
					Captain = "Para bagajda. Arabaya atlayin, Rook pistte bekliyor!",
					Lines = new string[2] { "Boone: Zirhli ama olumsuz degil. Duvar sevmez.", "Nyx: Onunuzu kesmeye calisiyorlar, sokak degistirin!" }
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Runway,
					Foes = 10,
					PerPlayer = 3,
					Level = 3,
					Boss = true,
					Text = "Pistte Marcus Kane'i bitir",
					Captain = "Pistte biri var... Bu Kane. Bizi satmislar.",
					Lines = new string[2] { "Kane: Cantalari birakin, belki bacaklariniz sizde kalir.", "Vex: Cevabi biliyorsunuz." },
					Stars = 4
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "4 yildizdan kurtul",
					Captain = "Sehirdeki her siren size calisiyor. Son bir gayret."
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Helipad,
					Radius = 30f,
					Text = "Rook'un helikopterine yetis",
					Captain = "Rook pervaneyi dondurdu. Eve gidiyoruz."
				}
			}
		},
		new Mission
		{
			Id = 22,
			Group = 0,
			Story = true,
			Title = "CAM EV",
			Info = "Kuyumcu isi, arabadaki bomba ve bir hain",
			Reward = 190000,
			Start = P(-660f, -240f, 37f),
			StartRoad = true,
			CarModel = "sultan",
			Gang = "guard",
			Hour = 13,
			Par = 780,
			Intro = "Vangelico. Vitrinde dort milyon, kapida iki bucuk guvenlik. Kulaga kolay geliyorsa bir seyi kacirmissinizdir.",
			Outro = "Elmaslar temiz, hain degil. Cam ev boyle yikilir.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.Points,
					Scene = true,
					Together = true,
					Points = new V3[2]
					{
						P(-660f, -240f, 37f),
						P(-629f, -239f, 38f)
					},
					At = Jewel,
					Seconds = 8,
					Radius = 6f,
					Text = "Iki alarm hattini AYNI ANDA kes",
					Captain = "Once sagir edelim. Iki hat, ayni saniye.",
					Lines = new string[1] { "Nyx: Magazanin alarmi eski. Kibar davranin, belki uyanmaz." }
				},
				new Step
				{
					Kind = StepKind.Rob,
					At = Jewel,
					Radius = 9f,
					Seconds = 40,
					MidFoes = 7,
					Level = 2,
					Text = "Vitrinleri bosalt, kapiyi tut",
					Captain = "Cami kirin, parlayani alin. Biri toplasin, biri kapiyi tutsun.",
					Lines = new string[2] { "Nyx: Kirk saniye. Sahte olanlari birakin. Evet, sahteler var.", "Boone: Guvenlik ikinci ekibi cagirmis. Bu iki bucuk degil!" }
				},
				new Step
				{
					Kind = StepKind.Car,
					Scene = true,
					Model = "schafter2",
					CarAt = P(-660f, -240f, 37f),
					At = P(1100f, -3100f, 5.9f),
					Radius = 30f,
					Count = 4,
					Every = 30,
					Foes = 2,
					Level = 1,
					MinSpeed = 14f,
					Text = "Arabada BOMBA var: 50'nin altina dusme!",
					Captain = "Arabaya binince kontagin altinda bir sey tikliyor. Yavaslarsaniz... yavaslamayin.",
					Lines = new string[3] { "Nyx: Hiz tetikli. Elli kilometrenin altinda sayac isler!", "Boone: Frene basan olursa bozusuruz!", "Nyx: Bu bombayi ancak bizden biri koyabilirdi..." }
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Port,
					Foes = 9,
					PerPlayer = 3,
					Level = 3,
					Boss = true,
					Text = "Limandaki haini bitir",
					Captain = "Limanda bekleyen alici bizi satan adammis. Pazarlik bitti.",
					Lines = new string[1] { "Kane: Elmaslari getirdiginiz icin tesekkurler. Artik olebilirsiniz." },
					Stars = 3
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Elmaslar cebinizde, polis ensenizde. Klasik bir sali."
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Grove,
					Road = true,
					Radius = 18f,
					Text = "Elmaslari Grove'daki aliciya teslim et",
					Captain = "Gercek alici Grove'da bekliyor. Bu sefer kim oldugunu iki kere kontrol ettim.",
					Lines = new string[2] { "Nyx: Hainin telefonu bende. Kane'in para rotasi da icinde.", "Vex: O zaman siradaki durak col." }
				}
			}
		},
		new Mission
		{
			Id = 23,
			Group = 0,
			Story = true,
			Title = "KAN YOLU",
			Info = "Para minibusunu durdur, yaraliyi hastaneye yetistir",
			Reward = 180000,
			Start = P(1175f, 2640f, 37.8f),
			StartRoad = true,
			CarModel = "dubsta",
			Gang = "lost",
			Hour = 15,
			Par = 840,
			Intro = "The Lost'un haftalik hasilati colden geciyor. Tek minibus, bol koruma, sifir tanik.",
			Outro = "Boone yasiyor. Hemsireye kamyonunu anlatiyor. Minibusten cikan makbuzlarda tek imza var: Kane'in muhasebecisi.",
			Steps = new Step[5]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Scene = true,
					At = Harmony,
					Road = true,
					Foes = 6,
					PerPlayer = 2,
					Level = 1,
					Text = "Yol kontrolunu ele gecir",
					Captain = "Once istasyondaki gozculeri susturun, konvoy onlardan haber bekliyor."
				},
				new Step
				{
					Kind = StepKind.Chase,
					Model = "speedo",
					Level = 2,
					Count = 3,
					Foes = 3,
					Text = "Para minibusunu durdur",
					Captain = "Minibus tuzagi sezdi, kaciyor! Soforu indirin.",
					Lines = new string[2] { "Boone: Ben de arkanizdayim, bir sey olursa... bir sey olmaz.", "Nyx: Arkadan mayin atiyorlar, izinden surme!" }
				},
				new Step
				{
					Kind = StepKind.Rob,
					Here = true,
					Radius = 14f,
					Seconds = 30,
					MidFoes = 7,
					Level = 2,
					Text = "Minibusu bosalt, cevreyi tut",
					Captain = "Kapilari acin, cantalari alin. Otuz saniye.",
					Lines = new string[2] { "Nyx: Motor sesleri. Cok fazla motor sesi.", "Boone: Vuruldum! Kahretsin, gomlegim yeniydi!" }
				},
				new Step
				{
					Kind = StepKind.Car,
					Model = "ambulance",
					At = Hospital,
					Road = true,
					Radius = 25f,
					Seconds = 540,
					Count = 5,
					Every = 30,
					Foes = 2,
					Level = 2,
					Text = "Boone'u hastaneye YETISTIR",
					Captain = "Boone kan kaybediyor. Yakinda bir ambulans buldum. Sormayin, surun!",
					Lines = new string[3] { "Boone: Isik goruyorum...", "Nyx: O far, Boone. Arkamizdalar.", "Boone: Sirene dokunmayan... pisman olur..." }
				},
				new Step
				{
					Kind = StepKind.Waves,
					At = Hospital,
					Road = true,
					Count = 2,
					Foes = 6,
					PerPlayer = 2,
					Level = 2,
					Text = "Ameliyat bitene kadar kapiyi tut",
					Captain = "Doktor iki dakika istedi. The Lost o iki dakikayi istemiyor."
				}
			}
		},
		new Mission
		{
			Id = 24,
			Group = 0,
			Story = true,
			Title = "SIFIR SAATI",
			Info = "Havaalani sabotaji, sehirde av, gokyuzunden kacis",
			Reward = 220000,
			Start = P(-1145f, -2864f, 13.9f),
			CarModel = "kuruma",
			Gang = "merc",
			Hour = 2,
			Par = 1020,
			Intro = "Kane bu gece ordusunu ucaklarla tasiyacak. Ucaklar kalkmayacak. Sonrasinda butun sehir pesinize dusecek, simdiden soyleyeyim.",
			Outro = "Sifir saati gecti, hala ayaktasiniz. Bunu kitaplara yazmazlar, cunku kimse inanmaz.",
			Steps = new Step[6]
			{
				new Step
				{
					Kind = StepKind.Kill,
					Quiet = true,
					Scene = true,
					At = Runway,
					Foes = 7,
					PerPlayer = 2,
					MidFoes = 7,
					Level = 2,
					Text = "Apron nobetcilerini SESSIZCE indir",
					Captain = "Apron isikli, nobetciler uyanik. Golgeden golgeye.",
					Lines = new string[1] { "Nyx: Kuleyi uyuttum. Nobetcileri uyutmak size kaldi." }
				},
				new Step
				{
					Kind = StepKind.Points,
					Points = new V3[4]
					{
						P(-1336f, -3044f, 13.9f),
						P(-1290f, -3070f, 13.9f),
						P(-1380f, -3010f, 13.9f),
						P(-1300f, -3010f, 13.9f)
					},
					At = Runway,
					Seconds = 7,
					Radius = 5f,
					MidFoes = 6,
					Level = 2,
					Text = "Dort patlayiciyi kur",
					Captain = "Dort yakit hatti. Dagilin, zaman bizim degil."
				},
				new Step
				{
					Kind = StepKind.Escape,
					At = Runway,
					Radius = 170f,
					Seconds = 55,
					Text = "PATLAMADAN KAC!",
					Captain = "Yakit hatlari zincirleme gidecek. KOSUN!"
				},
				new Step
				{
					Kind = StepKind.Survive,
					Seconds = 150,
					Stars = 4,
					Level = 2,
					Text = "Rook gelene kadar HAYATTA KAL",
					Captain = "Rook iki bucuk dakika uzakta. Butun sehir ise iki sokak.",
					Lines = new string[2] { "Rook: Yakit aliyorum. Evet, simdi. Sormayin.", "Nyx: Besinci yildiza az kaldi, tebrik mi etsem bilemedim." }
				},
				new Step
				{
					Kind = StepKind.Car,
					Scene = true,
					Model = "buzzard",
					CarAt = Helipad,
					Raw = true,
					At = Airfield,
					Radius = 110f,
					Count = 3,
					Every = 28,
					Air = 1,
					AirOnly = true,
					Foes = 2,
					Level = 2,
					Text = "Helikoptere bin, cole kac",
					Captain = "Helikopter pistte! Binin ve arkaniza bakmayin.",
					Lines = new string[2] { "Rook: Anahtar ustunde. Cizerseniz size satarim.", "Nyx: Kane'in pilotlari da havalandi!" }
				},
				new Step
				{
					Kind = StepKind.Kill,
					At = Airfield,
					Foes = 8,
					PerPlayer = 3,
					Level = 3,
					Boss = true,
					Text = "Kane'in son adamlarini bitir",
					Captain = "Iniste de karsilama komitesi var. Son perde.",
					Lines = new string[2] { "Nyx: Bunlar ordusunun son adamlari. Bundan sonra Kane yalniz.", "Vex: Yalniz ve sehrin en buyuk kasasinin basinda." }
				}
			}
		},
		new Mission
		{
			Id = 15,
			Group = 1,
			Title = "BUYUK KOSU",
			Info = "Colden Paleto'ya, okyanustan sehre. Uzun ve acimasiz",
			Reward = 60000,
			Start = BigRally[0],
			Route = BigRally,
			CarModel = "sultan",
			Rivals = 3,
			Hour = 17,
			Intro = "Haritanin yarisi onunde, diger yarisi camindan sekecek.",
			Steps = new Step[1] { Race(1500, "Butun haritayi gec, once bitir") }
		},
		new Mission
		{
			Id = 16,
			Group = 1,
			Title = "GECE HAYDUTLARI",
			Info = "Yagmur, gece, rakipler ve 3 yildiz polis",
			Reward = 50000,
			Start = NightCity[0],
			Route = NightCity,
			CarModel = "jester",
			Rivals = 3,
			Hour = 0,
			Weather = "RAIN",
			Intro = "Asfalt islak, polis uyanik, fren opsiyonel.",
			Steps = new Step[1] { Race(720, "Yaris! 15 saniye sonra polis pesinde", 3) }
		},
		new Mission
		{
			Id = 17,
			Group = 1,
			Title = "TOZ SEYTANLARI",
			Info = "Cross motorlarla colde 4 rakibe karsi",
			Reward = 40000,
			Start = Dirt[0],
			Route = Dirt,
			CarModel = "sanchez",
			Rivals = 4,
			Hour = 18,
			Intro = "Agzini kapali tut, kum girer. Gerisi serbest.",
			Steps = new Step[1] { Race(720, "Noktalardan gec, dusme") }
		},
		new Mission
		{
			Id = 18,
			Group = 1,
			Title = "CELIK SURU",
			Info = "Tonlarca agirlikla sehir ici. Ezip gecmek serbest",
			Reward = 40000,
			Start = Trucks[0],
			Route = Trucks,
			CarModel = "phantom",
			Rivals = 3,
			Hour = 14,
			Intro = "Sekiz ton celik, sifir sabir. Seritler sadece oneri.",
			Steps = new Step[1] { Race(720, "Ez, gec, once bitir") }
		},
		new Mission
		{
			Id = 19,
			Group = 1,
			Title = "KIRMIZI IBRE",
			Info = "Sehir merkezinde 2 tur, 5 rakip, hiper araba",
			Reward = 55000,
			Start = Laps[0],
			Route = Laps,
			CarModel = "t20",
			Rivals = 5,
			Hour = 20,
			Intro = "Ibre kirmizida baslar, kirmizida biter.",
			Steps = new Step[1] { Race(720, "2 tur: once bitir") }
		},
		new Mission
		{
			Id = 20,
			Group = 1,
			Title = "FIRTINA KIRAN",
			Info = "Firtina, deniz mayinlari ve pesinizde silahli botlar",
			Reward = 50000,
			Rivals = 3,
			Weather = "THUNDER",
			Gang = "merc",
			Start = Sea[0],
			Route = Sea,
			CarModel = "jetmax",
			Free = true,
			Water = true,
			Ring = 30f,
			Hour = 12,
			Intro = "Firtina cikti, sular mayinli. Her noktada bir guc alirsin, E ile kullan.",
			Steps = new Step[1] { Race(720, "Mayinlardan kac, gucleri kullan (E), once bitir") }
		},
		new Mission
		{
			Id = 21,
			Group = 1,
			Title = "GOK AVCILARI",
			Info = "Hava mayinlari, ucaksavar ve 2 rakip pilot",
			Reward = 55000,
			Rivals = 2,
			Gang = "merc",
			Start = Sky[0],
			Route = Sky,
			CarModel = "buzzard2",
			Free = true,
			Air = true,
			Ring = 48f,
			Hour = 19,
			Intro = "Halkalar guc verir, E ile kullan. Kirmizi kurelere degme.",
			Steps = new Step[1] { Race(900, "Halkalardan gec, mayinlara degme, rakibi vur (E)") }
		},
		new Mission
		{
			Id = 25,
			Group = 2,
			Title = "HERKES PESINDE",
			Info = "6 dakika boyunca butun sehir pesinde",
			Reward = 90000,
			Start = P(385f, 310f, 103f),
			StartRoad = true,
			CarModel = "kuruma",
			Gang = "merc",
			Hour = 20,
			Par = 400,
			Intro = "Biri basiniza odul koymus. Alti dakika sonra odul dusuyor. O ana kadar nefes alin yeter.",
			Steps = new Step[3]
			{
				new Step
				{
					Kind = StepKind.Survive,
					Seconds = 360,
					Stars = 3,
					Level = 1,
					Text = "Yakalanma, olme, dayan",
					Lines = new string[2] { "Nyx: Butun frekanslarda sizin tarifiniz geciyor.", "Nyx: Odul avcilari da yola cikmis. Kalabalik bir aksam olacak." }
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Odul dustu: polisten de kurtul",
					Captain = "Sure doldu, odul iptal. Geriye sadece polis kaldi. Izinizi kaybettirin."
				},
				new Step
				{
					Kind = StepKind.GoTo,
					At = Grove,
					Road = true,
					Radius = 18f,
					Text = "Grove'daki siginaga gir",
					Captain = "Siginak Grove'da. Iceri giren bu gece hic disari cikmamis sayilir."
				}
			}
		},
		new Mission
		{
			Id = 26,
			Group = 2,
			Title = "FRENE BASMA",
			Info = "Bomba yuklu otobus: yavaslarsan patlar",
			Reward = 90000,
			Start = P(285f, -600f, 43f),
			StartRoad = true,
			CarModel = "kuruma",
			Gang = "balla",
			Hour = 16,
			Par = 420,
			Intro = "Otobuste bir bomba var ve cok hassas. Yavaslayinca uzuluyor.",
			Steps = new Step[3]
			{
				new Step
				{
					Kind = StepKind.Car,
					Model = "bus",
					At = Sandy,
					Road = true,
					Radius = 30f,
					Count = 6,
					Every = 30,
					Foes = 3,
					Level = 1,
					MinSpeed = 12.5f,
					Text = "Otobusu cole gotur: 45'in altina dusme!",
					Captain = "Biri surer, digerleri pesine takilanlari dokur. Fren diye bir sey yok.",
					Lines = new string[2] { "Nyx: Kirk besin altinda sayac isler, ustunde sakinlesir.", "Boone: Ben bunu bir filmde gormustum. Sonu iyi bitiyordu. Galiba." }
				},
				new Step
				{
					Kind = StepKind.Escape,
					Here = true,
					Radius = 70f,
					Seconds = 25,
					Stars = 2,
					Text = "OTOBUSTEN IN ve UZAKLAS!",
					Captain = "Durdunuz, sayac son kez basladi! ATLAYIN VE KOSUN!"
				},
				new Step
				{
					Kind = StepKind.LoseCops,
					Text = "Polisten kurtul",
					Captain = "Otobus gitti, yolcu yoktu, bilet de yoktu. Polis gelmeden siz de yok olun."
				}
			}
		},
		new Mission
		{
			Id = 9,
			Group = 2,
			Title = "SON DIRENIS",
			Info = "Sonsuz dalga: dayanabildigin kadar dayan",
			Reward = 6000,
			Start = P(1100f, -3100f, 5.9f),
			CarModel = "baller",
			Gang = "merc",
			Hour = 0,
			Intro = "Liman sizin. Asil soru, kac dakika sizin kalacagi.",
			Steps = new Step[1]
			{
				new Step
				{
					Kind = StepKind.Waves,
					At = P(1100f, -3100f, 5.9f),
					Foes = 3,
					PerPlayer = 2,
					Count = 0,
					Text = "Dayanabildigin kadar dayan"
				}
			}
		}
	};

	public static readonly Mission[] All = Order.Select((byte id) => Array.Find(Raw, (Mission m) => m.Id == id)).ToArray();

	private static V3 P(float x, float y, float z)
	{
		return new V3(x, y, z);
	}

	private static Step Race(int seconds, string text, int stars = 0)
	{
		return new Step
		{
			Kind = StepKind.Race,
			Seconds = seconds,
			Text = text,
			Stars = stars
		};
	}
}
