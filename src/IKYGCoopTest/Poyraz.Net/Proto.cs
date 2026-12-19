using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Poyraz.Net;

public static class Proto
{
	public const ushort Magic = 23116;

	public const byte Version = 13;

	public const int Port = 29555;

	public const int MaxPlayers = 8;

	public const int MaxPacket = 1200;

	public const int TimeoutMs = 10000;

	public static byte[] Make(Msg type, Action<BinaryWriter> body = null)
	{
		using MemoryStream memoryStream = new MemoryStream(128);
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8);
		binaryWriter.Write((ushort)23116);
		binaryWriter.Write((byte)13);
		binaryWriter.Write((byte)type);
		body?.Invoke(binaryWriter);
		binaryWriter.Flush();
		return memoryStream.ToArray();
	}

	public static BinaryReader Open(byte[] data, int len, out Msg type)
	{
		type = (Msg)0;
		if (len < 4 || BitConverter.ToUInt16(data, 0) != 23116 || data[2] != 13)
		{
			return null;
		}
		type = (Msg)data[3];
		return new BinaryReader(new MemoryStream(data, 4, len - 4, writable: false), Encoding.UTF8);
	}

	public static string Clean(string s, int max)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = s ?? "";
		foreach (char c in text)
		{
			if (!char.IsControl(c) && c != '~')
			{
				stringBuilder.Append(c);
				if (stringBuilder.Length >= max)
				{
					break;
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	public static Socket NewSocket(int port)
	{
		Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		try
		{
			socket.EnableBroadcast = true;
			socket.ReceiveBufferSize = 1048576;
			socket.IOControl(-1744830452, new byte[4], null);
			socket.Bind(new IPEndPoint(IPAddress.Any, port));
			socket.Blocking = false;
			return socket;
		}
		catch
		{
			socket.Close();
			throw;
		}
	}
}
