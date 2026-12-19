namespace Poyraz.Net;

public class Step
{
	public StepKind Kind;

	public V3 At;

	public float Radius = 12f;

	public int Seconds;

	public int Foes;

	public int PerPlayer;

	public int Level;

	public int Count;

	public int MidFoes;

	public int Stars;

	public V3[] Points = new V3[0];

	public bool Together;

	public bool Quiet;

	public string Model = "";

	public V3 CarAt;

	public bool Raw;

	public bool Auto;

	public int Every = 40;

	public int Air;

	public bool AirOnly;

	public bool Scene;

	public string[] Lines = new string[0];

	public bool Here;

	public float MinSpeed;

	public float CarHeading;

	public bool Land;

	public string Guest = "";

	public bool Road;

	public bool Boss;

	public string Text = "";

	public string Captain = "";

	public bool NoCops
	{
		get
		{
			if (Kind != StepKind.Kill && Kind != StepKind.Car && (Kind != StepKind.Race || Stars != 0) && Kind != StepKind.Waves && Kind != StepKind.Points && Kind != StepKind.Escape && Kind != StepKind.Chase)
			{
				return Kind == StepKind.Bomb;
			}
			return true;
		}
	}

	public bool Drives
	{
		get
		{
			if (Kind != StepKind.Car)
			{
				return Kind == StepKind.Bomb;
			}
			return true;
		}
	}
}
