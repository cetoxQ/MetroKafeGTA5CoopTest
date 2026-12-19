using System.Collections.Generic;
using System.IO;

namespace Poyraz.Net;

public class NpcState
{
	public const int PerPacket = 15;

	public const byte Foe = 128;

	public uint Id;

	public int Model;

	public V3 Pos;

	public V3 Vel;

	public float Heading;

	public uint Vehicle;

	public sbyte Seat;

	public NFlags Flags;

	public uint Weapon;

	public byte Shots;

	public byte Role;

	public byte[] Look = new byte[24];

	public byte Owner;

	public uint Seq;

	public long At;

	public bool Has(NFlags f)
	{
		return (Flags & f) != 0;
	}

	public void Write(BinaryWriter w)
	{
		w.Write(Id);
		w.Write(Model);
		w.Write(Pos);
		w.Write(Vel);
		w.Write(Heading);
		w.Write(Vehicle);
		w.Write(Seat);
		w.Write((byte)Flags);
		w.Write(Weapon);
		w.Write(Shots);
		w.Write(Role);
		w.Write(Look);
	}

	public static NpcState Read(BinaryReader r)
	{
		NpcState npcState = new NpcState
		{
			Id = r.ReadUInt32(),
			Model = r.ReadInt32(),
			Pos = r.ReadV3(),
			Vel = r.ReadV3(),
			Heading = r.ReadF(),
			Vehicle = r.ReadUInt32(),
			Seat = r.ReadSByte(),
			Flags = (NFlags)r.ReadByte(),
			Weapon = r.ReadUInt32(),
			Shots = r.ReadByte(),
			Role = r.ReadByte(),
			Look = r.ReadBytes(24)
		};
		if (npcState.Look.Length != 24)
		{
			throw new EndOfStreamException();
		}
		return npcState;
	}

	public static void WriteBatch(BinaryWriter w, uint seq, List<NpcState> list, int from, int count)
	{
		w.Write(seq);
		w.Write((byte)count);
		for (int i = 0; i < count; i++)
		{
			list[from + i].Write(w);
		}
	}

	public static List<NpcState> ReadBatch(BinaryReader r, byte owner, long now)
	{
		uint seq = r.ReadUInt32();
		int num = r.ReadByte();
		List<NpcState> list = new List<NpcState>(num);
		for (int i = 0; i < num; i++)
		{
			NpcState npcState = Read(r);
			npcState.Owner = owner;
			npcState.Seq = seq;
			npcState.At = now;
			list.Add(npcState);
		}
		return list;
	}
}
