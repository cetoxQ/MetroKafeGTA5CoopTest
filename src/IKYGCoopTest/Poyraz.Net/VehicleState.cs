using System.IO;

namespace Poyraz.Net;

public class VehicleState
{
	public uint Seq;

	public uint Id;

	public int Model;

	public V3 Pos;

	public V3 Vel;

	public float Qx;

	public float Qy;

	public float Qz;

	public float Qw;

	public float Steer;

	public float Throttle;

	public float Brake;

	public float Rpm;

	public VFlags Flags;

	public byte Health = 100;

	public byte Sender;

	public long At;

	public bool Has(VFlags f)
	{
		return (Flags & f) != 0;
	}

	public void Write(BinaryWriter w)
	{
		w.Write(Seq);
		w.Write(Id);
		w.Write(Model);
		w.Write(Pos);
		w.Write(Vel);
		w.Write(Qx);
		w.Write(Qy);
		w.Write(Qz);
		w.Write(Qw);
		w.Write(Steer);
		w.Write(Throttle);
		w.Write(Brake);
		w.Write(Rpm);
		w.Write((ushort)Flags);
		w.Write(Health);
	}

	public static VehicleState Read(BinaryReader r)
	{
		return new VehicleState
		{
			Seq = r.ReadUInt32(),
			Id = r.ReadUInt32(),
			Model = r.ReadInt32(),
			Pos = r.ReadV3(),
			Vel = r.ReadV3(),
			Qx = r.ReadF(),
			Qy = r.ReadF(),
			Qz = r.ReadF(),
			Qw = r.ReadF(),
			Steer = r.ReadF(),
			Throttle = r.ReadF(),
			Brake = r.ReadF(),
			Rpm = r.ReadF(),
			Flags = (VFlags)r.ReadUInt16(),
			Health = r.ReadByte()
		};
	}
}
