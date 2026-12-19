using System.IO;

namespace Poyraz.Net;

public class VehicleLook
{
	public const int ModCount = 49;

	public uint Id;

	public byte Color1;

	public byte Color2;

	public string Plate = "";

	public short[] Mods = new short[49];

	public void Write(BinaryWriter w)
	{
		w.Write(Id);
		w.Write(Color1);
		w.Write(Color2);
		w.Write(Plate ?? "");
		short[] mods = Mods;
		foreach (short value in mods)
		{
			w.Write(value);
		}
	}

	public static VehicleLook Read(BinaryReader r)
	{
		VehicleLook vehicleLook = new VehicleLook
		{
			Id = r.ReadUInt32(),
			Color1 = r.ReadByte(),
			Color2 = r.ReadByte(),
			Plate = Proto.Clean(r.ReadString(), 8)
		};
		for (int i = 0; i < 49; i++)
		{
			vehicleLook.Mods[i] = r.ReadInt16();
		}
		return vehicleLook;
	}
}
