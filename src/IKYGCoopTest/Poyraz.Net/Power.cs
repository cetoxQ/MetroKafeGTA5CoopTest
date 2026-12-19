namespace Poyraz.Net;

public static class Power
{
	public const byte None = 0;

	public const byte Nitro = 1;

	public const byte Rocket = 2;

	public const byte Emp = 3;

	public const byte Mine = 4;

	public const byte Shield = 5;

	public static readonly string[] Names = new string[6] { "", "NITRO", "ROKET", "ELEKTRIK SOKU", "MAYIN", "KALKAN" };

	public const byte AskRocket = 20;

	public const byte AskEmp = 21;

	public const byte AskMine = 22;

	public const byte HitMine = 23;

	public const byte AskDrop = 24;
}
