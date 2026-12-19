using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Poyraz.Net;

public class LanClient : IDisposable
{
	private readonly Stopwatch _clock = Stopwatch.StartNew();

	private readonly object _lock = new object();

	private readonly ReliableBox _box = new ReliableBox();

	private readonly IPEndPoint _server;

	private readonly string _name;

	private readonly string _password;

	private Socket _sock;

	private Thread _thread;

	private volatile bool _run;

	private long _lastHeard;

	private long _nextHello;

	private long _nextPing;

	private readonly Dictionary<byte, PlayerState> _players = new Dictionary<byte, PlayerState>();

	private readonly Dictionary<byte, PlayerLook> _looks = new Dictionary<byte, PlayerLook>();

	private readonly Dictionary<uint, VehicleLook> _vlooks = new Dictionary<uint, VehicleLook>();

	private List<RosterEntry> _roster = new List<RosterEntry>();

	public readonly ConcurrentQueue<NetEvent> Events = new ConcurrentQueue<NetEvent>();

	public readonly ConcurrentQueue<VehicleState> Vehicles = new ConcurrentQueue<VehicleState>();

	public readonly ConcurrentQueue<List<NpcState>> Npcs = new ConcurrentQueue<List<NpcState>>();

	public readonly ConcurrentQueue<ProjectileState> Projectiles = new ConcurrentQueue<ProjectileState>();

	public volatile bool Connected;

	public volatile byte Id;

	public volatile byte HostId;

	public volatile byte Wish;

	public volatile bool Pvp;

	public volatile bool Traffic;

	public volatile bool Missions;

	public volatile MissionState Mission;

	public volatile string ServerName = "";

	public volatile string Error = "";

	public volatile int PingMs;

	public volatile WorldState World;

	public long Now => _clock.ElapsedMilliseconds;

	public bool IsHost
	{
		get
		{
			if (Connected)
			{
				return HostId == Id;
			}
			return false;
		}
	}

	public LanClient(IPEndPoint server, string name, string password = "")
	{
		_server = server;
		_name = name;
		_password = password ?? "";
	}

	public void Start()
	{
		_sock = Proto.NewSocket(0);
		_run = true;
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = "PoyrazClient"
		};
		_thread.Start();
	}

	public void Dispose()
	{
		if (_run)
		{
			_run = false;
			_thread.Join(500);
			if (Connected)
			{
				Raw(Proto.Make(Msg.Bye));
			}
			_sock.Close();
		}
	}

	public List<RosterEntry> Roster()
	{
		lock (_lock)
		{
			return _roster;
		}
	}

	public PlayerState Player(byte id)
	{
		lock (_lock)
		{
			_players.TryGetValue(id, out var value);
			return value;
		}
	}

	public PlayerLook Look(byte id)
	{
		lock (_lock)
		{
			_looks.TryGetValue(id, out var value);
			return value;
		}
	}

	public VehicleLook VLook(uint id)
	{
		lock (_lock)
		{
			_vlooks.TryGetValue(id, out var value);
			return value;
		}
	}

	public void Send(PlayerState s)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.Player, s.Write));
		}
	}

	public void Send(VehicleState s)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.Vehicle, s.Write));
		}
	}

	public void Send(PlayerLook s)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.PlayerLook, s.Write));
		}
	}

	public void Send(VehicleLook s)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.VehicleLook, s.Write));
		}
	}

	public void Send(ProjectileState s)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.Projectile, s.Write));
		}
	}

	public void Send(uint seq, List<NpcState> list, int from, int count)
	{
		if (Connected)
		{
			Raw(Proto.Make(Msg.Npc, (BinaryWriter w) =>
			{
				NpcState.WriteBatch(w, seq, list, from, count);
			}));
		}
	}

	public void Send(WorldState s)
	{
		if (IsHost)
		{
			Raw(Proto.Make(Msg.World, s.Write));
		}
	}

	public void Chat(string text)
	{
		Reliable(Rel.Chat, (BinaryWriter w) =>
		{
			w.Write(Proto.Clean(text, 120));
		});
	}

	public void Damage(byte target, int amount, uint weapon, bool byNpc = false)
	{
		Reliable(Rel.Damage, (BinaryWriter w) =>
		{
			w.Write(target);
			w.Write((ushort)Math.Max(0, Math.Min(500, amount)));
			w.Write(weapon);
			w.Write(byNpc);
		});
	}

	public void NpcDamage(byte owner, uint npc, int amount, uint weapon)
	{
		Reliable(Rel.NpcDamage, (BinaryWriter w) =>
		{
			w.Write(owner);
			w.Write(npc);
			w.Write((ushort)Math.Max(0, Math.Min(500, amount)));
			w.Write(weapon);
		});
	}

	public void Explosion(uint projectile, byte kind, V3 at)
	{
		Reliable(Rel.Explosion, (BinaryWriter w) =>
		{
			w.Write(projectile);
			w.Write(kind);
			w.Write(at);
		});
	}

	public void Send(MissionState s)
	{
		if (IsHost)
		{
			s.At = Now;
			Mission = s;
			Raw(Proto.Make(Msg.Mission, s.Write));
		}
	}

	public void Order(byte what, byte arg)
	{
		Reliable(Rel.Order, (BinaryWriter w) =>
		{
			w.Write(what);
			w.Write(arg);
		});
	}

	public void Killed(byte by)
	{
		Reliable(Rel.Kill, (BinaryWriter w) =>
		{
			w.Write(by);
		});
	}

	private void Reliable(Rel t, Action<BinaryWriter> body)
	{
		if (!Connected)
		{
			return;
		}
		lock (_lock)
		{
			Raw(_box.Add(t, body, Now));
		}
	}

	private void Raw(byte[] d)
	{
		try
		{
			_sock.SendTo(d, _server);
		}
		catch (SocketException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void Loop()
	{
		byte[] array = new byte[2048];
		while (_run)
		{
			long now = Now;
			if (Connected && now - _lastHeard > 10000)
			{
				Drop("Sunucudan yanit yok.");
			}
			if (!Connected && now >= _nextHello)
			{
				_nextHello = now + 1000;
				Raw(Proto.Make(Msg.Hello, (BinaryWriter w) =>
				{
					w.Write(_name);
					w.Write(_password);
				}));
			}
			if (Connected && now >= _nextPing)
			{
				_nextPing = now + 500;
				Raw(Proto.Make(Msg.Ping, (BinaryWriter w) =>
				{
					w.Write(now);
					w.Write((ushort)Math.Min(9999, PingMs));
				}));
			}
			lock (_lock)
			{
				_box.Resend(now, Raw);
			}
			EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
			int n;
			try
			{
				if (!_sock.Poll(10000, SelectMode.SelectRead))
				{
					continue;
				}
				n = _sock.ReceiveFrom(array, ref remoteEP);
				goto IL_0150;
			}
			catch (SocketException)
			{
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			continue;
			IL_0150:
			if (remoteEP.Equals(_server))
			{
				try
				{
					Handle(array, n);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void Drop(string why)
	{
		Connected = false;
		Error = why;
		World = null;
		Mission = null;
		lock (_lock)
		{
			_players.Clear();
			_looks.Clear();
			_vlooks.Clear();
			_roster = new List<RosterEntry>();
		}
	}

	private void Handle(byte[] buf, int n)
	{
		BinaryReader binaryReader = Proto.Open(buf, n, out var type);
		if (binaryReader == null)
		{
			return;
		}
		long num = (_lastHeard = Now);
		switch (type)
		{
		case Msg.Welcome:
			if (!Connected)
			{
				lock (_lock)
				{
					_box.ForgetSeen();
				}
			}
			Id = binaryReader.ReadByte();
			ServerName = binaryReader.ReadString();
			Error = "";
			Connected = true;
			break;
		case Msg.Reject:
			Drop(binaryReader.ReadString());
			if (Error != "")
			{
				_nextHello = num + 5000;
			}
			break;
		case Msg.Bye:
			Drop("Sunucu kapandi.");
			break;
		case Msg.Pong:
			PingMs = (int)(num - binaryReader.ReadInt64());
			break;
		case Msg.Ack:
			lock (_lock)
			{
				_box.Acked(binaryReader.ReadUInt32());
				break;
			}
		case Msg.Roster:
		{
			byte hostId = binaryReader.ReadByte();
			bool pvp = binaryReader.ReadBoolean();
			bool traffic = binaryReader.ReadBoolean();
			bool missions = binaryReader.ReadBoolean();
			int num2 = binaryReader.ReadByte();
			List<RosterEntry> list = new List<RosterEntry>();
			for (int num3 = 0; num3 < num2; num3++)
			{
				list.Add(new RosterEntry
				{
					Id = binaryReader.ReadByte(),
					Name = binaryReader.ReadString(),
					Ping = binaryReader.ReadUInt16()
				});
			}
			Wish = (byte)((binaryReader.BaseStream.Position < binaryReader.BaseStream.Length) ? binaryReader.ReadByte() : 0);
			HostId = hostId;
			Pvp = pvp;
			Traffic = traffic;
			Missions = missions;
			lock (_lock)
			{
				_roster = list;
				foreach (byte item in _players.Keys.Where((byte k) => list.All((RosterEntry e) => e.Id != k)).ToList())
				{
					_players.Remove(item);
					_looks.Remove(item);
				}
				break;
			}
		}
		case Msg.World:
			binaryReader.ReadByte();
			World = WorldState.Read(binaryReader);
			break;
		case Msg.Mission:
		{
			binaryReader.ReadByte();
			MissionState missionState = MissionState.Read(binaryReader);
			missionState.At = num;
			MissionState mission = Mission;
			if (mission == null || missionState.Seq > mission.Seq || num - mission.At > 1000)
			{
				Mission = missionState;
			}
			break;
		}
		case Msg.Player:
		{
			byte key2 = binaryReader.ReadByte();
			PlayerState playerState = PlayerState.Read(binaryReader);
			playerState.At = num;
			lock (_lock)
			{
				if (!_players.TryGetValue(key2, out var value2) || playerState.Seq > value2.Seq || num - value2.At >= 1000)
				{
					_players[key2] = playerState;
				}
				break;
			}
		}
		case Msg.Vehicle:
		{
			byte sender = binaryReader.ReadByte();
			VehicleState vehicleState = VehicleState.Read(binaryReader);
			vehicleState.Sender = sender;
			vehicleState.At = num;
			Vehicles.Enqueue(vehicleState);
			while (Vehicles.Count > 2000)
			{
				Vehicles.TryDequeue(out var _);
			}
			break;
		}
		case Msg.Npc:
		{
			byte owner = binaryReader.ReadByte();
			Npcs.Enqueue(NpcState.ReadBatch(binaryReader, owner, num));
			while (Npcs.Count > 300)
			{
				Npcs.TryDequeue(out var _);
			}
			break;
		}
		case Msg.Projectile:
		{
			byte owner2 = binaryReader.ReadByte();
			ProjectileState projectileState = ProjectileState.Read(binaryReader);
			projectileState.Owner = owner2;
			projectileState.At = num;
			Projectiles.Enqueue(projectileState);
			while (Projectiles.Count > 500)
			{
				Projectiles.TryDequeue(out var _);
			}
			break;
		}
		case Msg.PlayerLook:
		{
			byte key = binaryReader.ReadByte();
			PlayerLook value = PlayerLook.Read(binaryReader);
			lock (_lock)
			{
				_looks[key] = value;
				break;
			}
		}
		case Msg.VehicleLook:
		{
			binaryReader.ReadByte();
			VehicleLook vehicleLook = VehicleLook.Read(binaryReader);
			lock (_lock)
			{
				if (_vlooks.Count > 500)
				{
					_vlooks.Clear();
				}
				_vlooks[vehicleLook.Id] = vehicleLook;
				break;
			}
		}
		case Msg.Reliable:
		{
			uint rid = binaryReader.ReadUInt32();
			Raw(Proto.Make(Msg.Ack, (BinaryWriter w) =>
			{
				w.Write(rid);
			}));
			lock (_lock)
			{
				if (!_box.FirstTime(rid))
				{
					break;
				}
			}
			NetEvent netEvent = new NetEvent
			{
				Type = (Rel)binaryReader.ReadByte(),
				From = binaryReader.ReadByte()
			};
			if (netEvent.Type == Rel.Chat)
			{
				netEvent.Text = binaryReader.ReadString();
			}
			else if (netEvent.Type == Rel.Damage)
			{
				netEvent.Amount = binaryReader.ReadUInt16();
				netEvent.Weapon = binaryReader.ReadUInt32();
				netEvent.ByNpc = binaryReader.ReadBoolean();
			}
			else if (netEvent.Type == Rel.Kill)
			{
				netEvent.Other = binaryReader.ReadByte();
			}
			else if (netEvent.Type == Rel.NpcDamage)
			{
				netEvent.Target = binaryReader.ReadUInt32();
				netEvent.Amount = binaryReader.ReadUInt16();
				netEvent.Weapon = binaryReader.ReadUInt32();
			}
			else if (netEvent.Type == Rel.Order)
			{
				netEvent.Other = binaryReader.ReadByte();
				netEvent.Amount = binaryReader.ReadByte();
			}
			else if (netEvent.Type == Rel.Explosion)
			{
				netEvent.Target = binaryReader.ReadUInt32();
				netEvent.Other = binaryReader.ReadByte();
				netEvent.Pos = binaryReader.ReadV3();
			}
			Events.Enqueue(netEvent);
			break;
		}
		case Msg.Ping:
		case Msg.Check:
		case Msg.CheckResult:
			break;
		}
	}
}
