using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;

namespace Poyraz.Net;

public static class Discovery
{
	public static List<ServerInfo> Find(int waitMs = 600, int port = 29555)
	{
		Dictionary<string, ServerInfo> dictionary = new Dictionary<string, ServerInfo>();
		using (Socket socket = Proto.NewSocket(0))
		{
			byte[] buffer = Proto.Make(Msg.Discover);
			HashSet<IPAddress> hashSet = new HashSet<IPAddress>
			{
				IPAddress.Broadcast,
				IPAddress.Loopback
			};
			foreach (NetworkInterface item in from x in NetworkInterface.GetAllNetworkInterfaces()
				where x.OperationalStatus == OperationalStatus.Up
				select x)
			{
				foreach (UnicastIPAddressInformation unicastAddress in item.GetIPProperties().UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork && unicastAddress.IPv4Mask != null)
					{
						byte[] addressBytes = unicastAddress.Address.GetAddressBytes();
						byte[] addressBytes2 = unicastAddress.IPv4Mask.GetAddressBytes();
						for (int num = 0; num < 4; num++)
						{
							addressBytes[num] |= (byte)(~addressBytes2[num]);
						}
						hashSet.Add(new IPAddress(addressBytes));
					}
				}
			}
			HashSet<string> hashSet2 = new HashSet<string>(from x in NetworkInterface.GetAllNetworkInterfaces().SelectMany((NetworkInterface x) => x.GetIPProperties().UnicastAddresses)
				select x.Address.ToString());
			byte[] array = new byte[2048];
			Stopwatch stopwatch = Stopwatch.StartNew();
			long num2 = 0L;
			while (stopwatch.ElapsedMilliseconds < waitMs)
			{
				if (stopwatch.ElapsedMilliseconds >= num2)
				{
					num2 = stopwatch.ElapsedMilliseconds + 350;
					foreach (IPAddress item2 in hashSet)
					{
						try
						{
							socket.SendTo(buffer, new IPEndPoint(item2, port));
						}
						catch (SocketException)
						{
						}
					}
				}
				EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
				int len;
				try
				{
					if (!socket.Poll(10000, SelectMode.SelectRead))
					{
						continue;
					}
					len = socket.ReceiveFrom(array, ref remoteEP);
					goto IL_0223;
				}
				catch (SocketException)
				{
				}
				continue;
				IL_0223:
				BinaryReader binaryReader = Proto.Open(array, len, out var type);
				if (binaryReader != null && type == Msg.Announce)
				{
					IPEndPoint iPEndPoint = (IPEndPoint)remoteEP;
					if (hashSet2.Contains(iPEndPoint.Address.ToString()))
					{
						iPEndPoint = new IPEndPoint(IPAddress.Loopback, iPEndPoint.Port);
					}
					try
					{
						dictionary[iPEndPoint.ToString()] = new ServerInfo
						{
							EndPoint = iPEndPoint,
							Name = Proto.Clean(binaryReader.ReadString(), 32),
							Players = binaryReader.ReadByte(),
							Max = binaryReader.ReadByte(),
							Pvp = binaryReader.ReadBoolean(),
							Traffic = binaryReader.ReadBoolean(),
							Locked = binaryReader.ReadBoolean(),
							Missions = binaryReader.ReadBoolean()
						};
					}
					catch (IOException)
					{
					}
				}
			}
		}
		return dictionary.Values.OrderBy((ServerInfo x) => x.Name).ToList();
	}

	public static string Check(IPEndPoint server, string password, int waitMs = 1500)
	{
		using (Socket socket = Proto.NewSocket(0))
		{
			byte[] buffer = Proto.Make(Msg.Check, (BinaryWriter w) =>
			{
				w.Write(password ?? "");
			});
			byte[] array = new byte[2048];
			Stopwatch stopwatch = Stopwatch.StartNew();
			long num = 0L;
			while (stopwatch.ElapsedMilliseconds < waitMs)
			{
				EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
				int len;
				try
				{
					if (stopwatch.ElapsedMilliseconds >= num)
					{
						num = stopwatch.ElapsedMilliseconds + 400;
						socket.SendTo(buffer, server);
					}
					if (!socket.Poll(10000, SelectMode.SelectRead))
					{
						continue;
					}
					len = socket.ReceiveFrom(array, ref remoteEP);
					goto IL_009b;
				}
				catch (SocketException)
				{
					Thread.Sleep(20);
				}
				continue;
				IL_009b:
				BinaryReader binaryReader = Proto.Open(array, len, out var type);
				if (binaryReader != null && type == Msg.CheckResult && remoteEP.Equals(server))
				{
					try
					{
						return binaryReader.ReadString();
					}
					catch (IOException)
					{
					}
				}
			}
		}
		return null;
	}
}
