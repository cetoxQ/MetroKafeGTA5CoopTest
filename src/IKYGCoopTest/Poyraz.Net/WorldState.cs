using System.IO;

namespace Poyraz.Net;

public class WorldState
{
	public int Seconds;

	public uint Weather1;

	public uint Weather2;

	public float Mix;

	public float Rain;

	public float Wind;

	public void Write(BinaryWriter w)
	{
		w.Write(Seconds);
		w.Write(Weather1);
		w.Write(Weather2);
		w.Write(Mix);
		w.Write(Rain);
		w.Write(Wind);
	}

	public static WorldState Read(BinaryReader r)
	{
		WorldState worldState = new WorldState
		{
			Seconds = r.ReadInt32(),
			Weather1 = r.ReadUInt32(),
			Weather2 = r.ReadUInt32(),
			Mix = r.ReadF(),
			Rain = r.ReadF(),
			Wind = r.ReadF()
		};
		if (worldState.Seconds < 0 || worldState.Seconds >= 86400)
		{
			throw new InvalidDataException("saat");
		}
		return worldState;
	}
}
