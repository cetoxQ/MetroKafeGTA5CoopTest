using System.IO;

namespace Poyraz.Net;

public class PlayerLook
{
	public short[] Comp = new short[36];

	public short[] Prop = new short[10];

	public void Write(BinaryWriter w)
	{
		short[] comp = Comp;
		foreach (short value in comp)
		{
			w.Write(value);
		}
		comp = Prop;
		foreach (short value2 in comp)
		{
			w.Write(value2);
		}
	}

	public static PlayerLook Read(BinaryReader r)
	{
		PlayerLook playerLook = new PlayerLook();
		for (int i = 0; i < 36; i++)
		{
			playerLook.Comp[i] = r.ReadInt16();
		}
		for (int j = 0; j < 10; j++)
		{
			playerLook.Prop[j] = r.ReadInt16();
		}
		return playerLook;
	}

	public bool Same(PlayerLook o)
	{
		if (o == null)
		{
			return false;
		}
		for (int i = 0; i < 36; i++)
		{
			if (Comp[i] != o.Comp[i])
			{
				return false;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			if (Prop[j] != o.Prop[j])
			{
				return false;
			}
		}
		return true;
	}
}
