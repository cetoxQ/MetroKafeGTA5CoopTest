using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Poyraz.Net;

public class LanServer : IDisposable
{
	private class Client
	{
		public byte Id;

		public string Name;

		public IPEndPoint Ep;

		public long Seen;

		public long Joined;

		public long LastState = -99999L;

		public ushort Ping;

		public readonly ReliableBox Box = new ReliableBox();
	}

	private readonly Dictionary<string, Client> _clients = new Dictionary<string, Client>();

	private readonly object _lock = new object();

	private readonly Stopwatch _clock = Stopwatch.StartNew();

	private Socket _sock;

	private Thread _thread;

	private volatile bool _run;

	private long _nextTick;

	private long _nextRoster;

	private long _joinCounter;

	public const string WrongPassword = "Parola yanlis.";

	private readonly Dictionary<string, List<long>> _wrong = new Dictionary<string, List<long>>();

	public volatile byte Wish;

	private volatile MissionState _live;

	public string Name { get; private set; }

	public string Password { get; private set; }

	public bool Pvp { get; private set; }

	public bool Traffic { get; private set; }

	public bool Missions { get; private set; }

	public int Max { get; private set; }

	public int Port { get; private set; }

	public bool Running => _run;

	public MissionState Live
	{
		get
		{
			MissionState live = _live;
			if (!_run || live == null || _clock.ElapsedMilliseconds - live.At >= 5000)
			{
				return null;
			}
			return live;
		}
	}

	public void Start(string name, int max, bool pvp, bool traffic, int port = 29555, string password = "", bool missions = false)
	{
		if (!_run)
		{
			Name = Proto.Clean(name, 32);
			if (Name == "")
			{
				Name = "IKYG";
			}
			Max = Math.Max(2, Math.Min(8, max));
			Pvp = pvp;
			Traffic = traffic;
			Missions = missions;
			Port = port;
			Password = Proto.Clean(password, 20);
			_wrong.Clear();
			_sock = Proto.NewSocket(port);
			_live = null;
			Wish = 0;
			_run = true;
			_thread = new Thread(Loop)
			{
				IsBackground = true,
				Name = "PoyrazServer",
				Priority = ThreadPriority.AboveNormal
			};
			_thread.Start();
		}
	}

	public List<RosterEntry> Players()
	{
		lock (_lock)
		{
			return (from c in _clients.Values
				orderby c.Joined
				select new RosterEntry
				{
					Id = c.Id,
					Name = c.Name,
					Ping = c.Ping,
					InGame = (_clock.ElapsedMilliseconds - c.LastState < 3000)
				}).ToList();
		}
	}

	public void Dispose()
	{
		if (!_run)
		{
			return;
		}
		_run = false;
		_thread.Join(1000);
		lock (_lock)
		{
			foreach (Client value in _clients.Values)
			{
				Send(Proto.Make(Msg.Bye), value.Ep);
			}
			_clients.Clear();
		}
		_sock.Close();
	}

	private void Loop()
	{
		byte[] array = new byte[2048];
		while (_run)
		{
			EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
			int num = 0;
			try
			{
				if (_sock.Poll(10000, SelectMode.SelectRead))
				{
					num = _sock.ReceiveFrom(array, ref remoteEP);
				}
			}
			catch (SocketException)
			{
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			lock (_lock)
			{
				if (num > 0)
				{
					try
					{
						Handle(array, num, (IPEndPoint)remoteEP);
					}
					catch (Exception)
					{
					}
				}
				Tick();
			}
		}
	}

	private void Tick()
	{
		long elapsedMilliseconds = _clock.ElapsedMilliseconds;
		if (elapsedMilliseconds < _nextTick)
		{
			return;
		}
		_nextTick = elapsedMilliseconds + 20;
		foreach (Client item in _clients.Values.ToList())
		{
			if (elapsedMilliseconds - item.Seen > 10000)
			{
				_clients.Remove(item.Ep.ToString());
				_nextRoster = 0L;
				continue;
			}
			IPEndPoint ep = item.Ep;
			item.Box.Resend(elapsedMilliseconds, (byte[] d) =>
			{
				Send(d, ep);
			});
		}
		if (elapsedMilliseconds >= _nextRoster)
		{
			_nextRoster = elapsedMilliseconds + 1000;
			SendRoster();
		}
	}

	private void SendRoster()
	{
		if (_clients.Count == 0)
		{
			return;
		}
		Client host = HostClient();
		byte[] d = Proto.Make(Msg.Roster, (BinaryWriter w) =>
		{
			w.Write(host.Id);
			w.Write(Pvp);
			w.Write(Traffic);
			w.Write(Missions);
			w.Write((byte)_clients.Count);
			foreach (Client value in _clients.Values)
			{
				w.Write(value.Id);
				w.Write(value.Name);
				w.Write(value.Ping);
			}
			w.Write(Wish);
		});
		foreach (Client value2 in _clients.Values)
		{
			Send(d, value2.Ep);
		}
	}

	private Client HostClient()
	{
		return _clients.Values.OrderBy((Client c) => c.Joined).First();
	}

	private void Handle(byte[] buf, int n, IPEndPoint from)
	{
		BinaryReader binaryReader = Proto.Open(buf, n, out var type);
		if (binaryReader == null)
		{
			if (n >= 4 && BitConverter.ToUInt16(buf, 0) == 23116 && buf[3] == 3)
			{
				Reject(from, "Surumler farkli. Iki bilgisayarda da ayni launcher olmali.");
			}
			return;
		}
		if (type == Msg.Discover)
		{
			Send(Proto.Make(Msg.Announce, (BinaryWriter w) =>
			{
				w.Write(Name);
				w.Write((byte)_clients.Count);
				w.Write((byte)Max);
				w.Write(Pvp);
				w.Write(Traffic);
				w.Write(Password != "");
				w.Write(Missions);
			}), from);
			return;
		}
		long elapsedMilliseconds = _clock.ElapsedMilliseconds;
		_clients.TryGetValue(from.ToString(), out var c);
		switch (type)
		{
		case Msg.Check:
		{
			string no = Refuse(binaryReader.ReadString(), from, elapsedMilliseconds);
			if (no == "" && _clients.Count >= Max)
			{
				no = "Sunucu dolu (" + Max + " kisi).";
			}
			Send(Proto.Make(Msg.CheckResult, (BinaryWriter w) =>
			{
				w.Write(no);
			}), from);
			return;
		}
		case Msg.Hello:
		{
			string name = Proto.Clean(binaryReader.ReadString(), 20);
			string pass = binaryReader.ReadString();
			if (c == null)
			{
				string text = Refuse(pass, from, elapsedMilliseconds);
				if (text != "")
				{
					Reject(from, text);
					return;
				}
				if (_clients.Count >= Max)
				{
					Reject(from, "Sunucu dolu (" + Max + " kisi).");
					return;
				}
				byte id;
				for (id = 1; _clients.Values.Any((Client x) => x.Id == id); id++)
				{
				}
				if (name == "")
				{
					name = "Oyuncu " + id;
				}
				string text2 = name;
				int num = 2;
				while (_clients.Values.Any((Client x) => x.Name == name))
				{
					name = text2 + " (" + num++ + ")";
				}
				c = new Client
				{
					Id = id,
					Name = name,
					Ep = from,
					Joined = ++_joinCounter
				};
				_clients[from.ToString()] = c;
				_nextRoster = 0L;
			}
			c.Seen = elapsedMilliseconds;
			Send(Proto.Make(Msg.Welcome, (BinaryWriter w) =>
			{
				w.Write(c.Id);
				w.Write(Name);
			}), from);
			return;
		}
		}
		if (c == null)
		{
			if (type == Msg.Ping)
			{
				Reject(from, "");
			}
			return;
		}
		c.Seen = elapsedMilliseconds;
		switch (type)
		{
		case Msg.Bye:
			_clients.Remove(from.ToString());
			_nextRoster = 0L;
			break;
		case Msg.Ping:
		{
			long stamp = binaryReader.ReadInt64();
			c.Ping = binaryReader.ReadUInt16();
			Send(Proto.Make(Msg.Pong, (BinaryWriter w) =>
			{
				w.Write(stamp);
			}), from);
			break;
		}
		case Msg.Ack:
			c.Box.Acked(binaryReader.ReadUInt32());
			break;
		case Msg.World:
		case Msg.Mission:
			if (HostClient() != c || n > 1200)
			{
				break;
			}
			Relay(type, c, buf, n);
			if (type != Msg.Mission)
			{
				break;
			}
			try
			{
				MissionState missionState = MissionState.Read(binaryReader);
				missionState.At = elapsedMilliseconds;
				_live = missionState;
				if (missionState.Active)
				{
					Wish = 0;
				}
				break;
			}
			catch (IOException)
			{
				break;
			}
		case Msg.Player:
			c.LastState = elapsedMilliseconds;
			goto case Msg.Vehicle;
		case Msg.Vehicle:
		case Msg.PlayerLook:
		case Msg.VehicleLook:
		case Msg.Npc:
		case Msg.Projectile:
			if (n <= 1200)
			{
				Relay(type, c, buf, n);
			}
			break;
		case Msg.Reliable:
			HandleReliable(c, binaryReader, elapsedMilliseconds);
			break;
		}
	}

	private string Refuse(string pass, IPEndPoint from, long now)
	{
		if (Password == "")
		{
			return "";
		}
		string key = from.Address.ToString();
		if (!_wrong.TryGetValue(key, out var value))
		{
			value = (_wrong[key] = new List<long>());
		}
		value.RemoveAll((long x) => now - x > 30000);
		if (value.Count >= 8)
		{
			return "Cok fazla yanlis parola. Yarim dakika bekle.";
		}
		if (pass == Password)
		{
			value.Clear();
			return "";
		}
		if (pass != "")
		{
			value.Add(now);
		}
		return "Parola yanlis.";
	}

	private void HandleReliable(Client c, BinaryReader r, long now)
	{
		uint id = r.ReadUInt32();
		Send(Proto.Make(Msg.Ack, (BinaryWriter w) =>
		{
			w.Write(id);
		}), c.Ep);
		if (!c.Box.FirstTime(id))
		{
			return;
		}
		switch ((Rel)r.ReadByte())
		{
		case Rel.Chat:
		{
			string text = Proto.Clean(r.ReadString(), 120);
			if (!(text != ""))
			{
				break;
			}
			{
				foreach (Client value in _clients.Values)
				{
					SendRel(value, Rel.Chat, (BinaryWriter w) =>
					{
						w.Write(c.Id);
						w.Write(text);
					}, now);
				}
				break;
			}
		}
		case Rel.Damage:
		{
			byte target = r.ReadByte();
			ushort amount2 = Math.Min(r.ReadUInt16(), (ushort)500);
			uint weapon2 = r.ReadUInt32();
			bool byNpc = r.ReadBoolean();
			Client client2 = _clients.Values.FirstOrDefault((Client x) => x.Id == target);
			if ((Pvp | byNpc) && client2 != null && client2 != c)
			{
				SendRel(client2, Rel.Damage, (BinaryWriter w) =>
				{
					w.Write(c.Id);
					w.Write(amount2);
					w.Write(weapon2);
					w.Write(byNpc);
				}, now);
			}
			break;
		}
		case Rel.NpcDamage:
		{
			byte owner = r.ReadByte();
			uint npc = r.ReadUInt32();
			ushort amount = Math.Min(r.ReadUInt16(), (ushort)500);
			uint weapon = r.ReadUInt32();
			Client client = _clients.Values.FirstOrDefault((Client x) => x.Id == owner);
			if (client != null && client != c)
			{
				SendRel(client, Rel.NpcDamage, (BinaryWriter w) =>
				{
					w.Write(c.Id);
					w.Write(npc);
					w.Write(amount);
					w.Write(weapon);
				}, now);
			}
			break;
		}
		case Rel.Explosion:
		{
			uint pid = r.ReadUInt32();
			byte what2 = r.ReadByte();
			V3 at = r.ReadV3();
			{
				foreach (Client value2 in _clients.Values)
				{
					if (value2 != c)
					{
						SendRel(value2, Rel.Explosion, (BinaryWriter w) =>
						{
							w.Write(c.Id);
							w.Write(pid);
							w.Write(what2);
							w.Write(at);
						}, now);
					}
				}
				break;
			}
		}
		case Rel.Order:
		{
			byte what = r.ReadByte();
			byte arg = r.ReadByte();
			if (Missions)
			{
				SendRel(HostClient(), Rel.Order, (BinaryWriter w) =>
				{
					w.Write(c.Id);
					w.Write(what);
					w.Write(arg);
				}, now);
			}
			break;
		}
		case Rel.Kill:
		{
			byte killer = r.ReadByte();
			{
				foreach (Client value3 in _clients.Values)
				{
					SendRel(value3, Rel.Kill, (BinaryWriter w) =>
					{
						w.Write(killer);
						w.Write(c.Id);
					}, now);
				}
				break;
			}
		}
		}
	}

	private void SendRel(Client to, Rel type, Action<BinaryWriter> body, long now)
	{
		Send(to.Box.Add(type, body, now), to.Ep);
	}

	private void Relay(Msg type, Client from, byte[] buf, int n)
	{
		byte[] d = Proto.Make(type, (BinaryWriter w) =>
		{
			w.Write(from.Id);
			w.Write(buf, 4, n - 4);
		});
		foreach (Client value in _clients.Values)
		{
			if (value != from)
			{
				Send(d, value.Ep);
			}
		}
	}

	private void Reject(IPEndPoint to, string why)
	{
		Send(Proto.Make(Msg.Reject, (BinaryWriter w) =>
		{
			w.Write(why);
		}), to);
	}

	private void Send(byte[] d, IPEndPoint to)
	{
		try
		{
			_sock.SendTo(d, to);
		}
		catch (SocketException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
	}
}
