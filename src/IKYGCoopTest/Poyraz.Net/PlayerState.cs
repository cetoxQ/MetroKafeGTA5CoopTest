using System;
using System.IO;

namespace Poyraz.Net;

public class PlayerState
{
	public uint Seq;

	public int Model;

	public V3 Pos;

	public V3 Vel;

	public V3 Aim;

	public float Heading;

	public ushort Health;

	public ushort Armor;

	public uint Weapon;

	public PFlags Flags;

	public byte Shots;

	public uint Vehicle;

	public sbyte Seat;

	public byte Wanted;

	public long At;

	public bool Has(PFlags f)
	{
		return (Flags & f) != 0;
	}

	public void Write(BinaryWriter w)
	{
		w.Write(Seq);
		w.Write(Model);
		w.Write(Pos);
		w.Write(Vel);
		w.Write(Aim);
		w.Write(Heading);
		w.Write(Health);
		w.Write(Armor);
		w.Write(Weapon);
		w.Write((ushort)Flags);
		w.Write(Shots);
		w.Write(Vehicle);
		w.Write(Seat);
		w.Write(Wanted);
	}

	public static PlayerState Read(BinaryReader r)
	{
		return new PlayerState
		{
			Seq = r.ReadUInt32(),
			Model = r.ReadInt32(),
			Pos = r.ReadV3(),
			Vel = r.ReadV3(),
			Aim = r.ReadV3(),
			Heading = r.ReadF(),
			Health = r.ReadUInt16(),
			Armor = r.ReadUInt16(),
			Weapon = r.ReadUInt32(),
			Flags = (PFlags)r.ReadUInt16(),
			Shots = r.ReadByte(),
			Vehicle = r.ReadUInt32(),
			Seat = r.ReadSByte(),
			Wanted = Math.Min(r.ReadByte(), (byte)5)
		};
	}
}
