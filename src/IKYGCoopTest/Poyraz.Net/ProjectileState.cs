using System.IO;

namespace Poyraz.Net;

public class ProjectileState
{
	public uint Id;

	public uint Weapon;

	public uint Seq;

	public V3 Pos;

	public V3 Rot;

	public byte Owner;

	public long At;

	public void Write(BinaryWriter w)
	{
		w.Write(Id);
		w.Write(Seq);
		w.Write(Weapon);
		w.Write(Pos);
		w.Write(Rot);
	}

	public static ProjectileState Read(BinaryReader r)
	{
		return new ProjectileState
		{
			Id = r.ReadUInt32(),
			Seq = r.ReadUInt32(),
			Weapon = r.ReadUInt32(),
			Pos = r.ReadV3(),
			Rot = r.ReadV3()
		};
	}
}
