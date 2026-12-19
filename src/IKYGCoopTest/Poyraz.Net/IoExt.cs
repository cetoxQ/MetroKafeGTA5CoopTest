using System;
using System.IO;

namespace Poyraz.Net;

public static class IoExt
{
	public static void Write(this BinaryWriter w, V3 v)
	{
		w.Write(v.X);
		w.Write(v.Y);
		w.Write(v.Z);
	}

	public static V3 ReadV3(this BinaryReader r)
	{
		return new V3(r.ReadF(), r.ReadF(), r.ReadF());
	}

	public static float ReadF(this BinaryReader r)
	{
		float num = r.ReadSingle();
		if (float.IsNaN(num) || float.IsInfinity(num) || Math.Abs(num) > 100000f)
		{
			throw new InvalidDataException("sayi");
		}
		return num;
	}
}
