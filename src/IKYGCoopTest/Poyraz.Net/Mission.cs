namespace Poyraz.Net;

public class Mission
{
	public byte Id;

	public string Title;

	public string Info;

	public string Intro;

	public string Outro = "";

	public int Reward;

	public V3 Start;

	public string CarModel = "";

	public string Gang = "balla";

	public Step[] Steps;

	public V3[] Route;

	public int Rivals;

	public bool Story;

	public bool StartRoad;

	public int Group = 2;

	public int Hour = -1;

	public int Par;

	public string Weather = "";

	public bool Free;

	public bool Water;

	public bool Air;

	public float Ring = 22f;

	public bool IsRace => Route != null;

	public float Wide
	{
		get
		{
			if (!Air)
			{
				if (!Water)
				{
					return 2.4f;
				}
				return 8f;
			}
			return 15f;
		}
	}

	public float Deep
	{
		get
		{
			if (!Air)
			{
				if (!Water)
				{
					return 11f;
				}
				return 24f;
			}
			return 32f;
		}
	}
}
