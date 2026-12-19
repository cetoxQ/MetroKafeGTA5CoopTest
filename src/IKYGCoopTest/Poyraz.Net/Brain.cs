using System;
using System.Collections.Generic;
using System.Linq;

namespace Poyraz.Net;

public class Brain
{
	private class Drop
	{
		public V3 At;

		public long Due;
	}

	private long _nextEvent;

	private long _sideEnd;

	private long _preyEnd;

	private long _campNext;

	private byte _prey;

	private const int Fresh = 9000;

	private readonly Dictionary<byte, long> _born = new Dictionary<byte, long>();

	private readonly Dictionary<byte, V3> _spot = new Dictionary<byte, V3>();

	private readonly Dictionary<byte, long> _spotAt = new Dictionary<byte, long>();

	private int _events;

	private int _sideFrom;

	private int _bonus;

	private int _lastEvent;

	private int _turn;

	private byte _evN;

	private byte _thingN;

	private readonly Dictionary<byte, V3> _was = new Dictionary<byte, V3>();

	private readonly Dictionary<byte, V3> _speed = new Dictionary<byte, V3>();

	private readonly Dictionary<byte, long> _asked = new Dictionary<byte, long>();

	public int EventsTotal;

	private int _salvo;

	private byte _salvoWho;

	private long _salvoAt;

	private float _salvoLead;

	public MissionState S = new MissionState();

	private readonly IMissionWorld _w;

	private readonly Random _rnd = new Random();

	private Mission _m;

	private V3[] _at;

	private V3[] _route;

	private bool[] _snapped;

	private float[] _heads;

	private bool[] _atSnapped;

	private long _began;

	private long _stepAt;

	private long _last;

	private long _goAt;

	private long _endAt;

	private long _nextWave;

	private long _nextChase;

	private long _carGone;

	private long _firstFinish;

	private long _nextHelp;

	private long _stateSent;

	private long _snapFrom;

	private float _progress;

	private int _chased;

	private int _sinceLast;

	private bool _mid;

	private bool _changed;

	private bool _spawned;

	private bool _rally;

	private readonly HashSet<byte> _dead = new HashSet<byte>();

	private V3 _last2;

	private V3 _carWas;

	private V3 _carVel;

	private V3 _carSpot;

	private float _fuse;

	private float _carTurn;

	private long _carAt;

	private long _fuseFrom;

	private long _waitFrom;

	private long _lastDrop;

	private bool _carWait;

	private float _ms = 99f;

	private readonly List<Drop> _drops = new List<Drop>();

	private uint _seq;

	private bool _loud;

	private float[] _hold;

	private long _farSince;

	private long _nextTry;

	private long _nextStar;

	private bool Night
	{
		get
		{
			if (_m.Hour < 19)
			{
				if (_m.Hour >= 0)
				{
					return _m.Hour < 6;
				}
				return false;
			}
			return true;
		}
	}

	public bool Busy => S.Phase != Phase.Idle;

	private void Tell(EvKind kind, byte by, byte who, V3 pos)
	{
		S.Events.Add(new Ev
		{
			N = ++_evN,
			Kind = kind,
			By = by,
			Who = who,
			Pos = pos
		});
		if (S.Events.Count > 6)
		{
			S.Events.RemoveAt(0);
		}
		_changed = true;
	}

	private void Say(byte news)
	{
		Tell(EvKind.News, 0, news, default);
	}

	private void Put(byte kind, V3 pos, long now)
	{
		S.Things.Add(new Thing
		{
			Id = ++_thingN,
			Kind = kind,
			Pos = pos,
			Born = now
		});
		_changed = true;
		if (S.Things.Count > 8)
		{
			S.Things.RemoveAt(0);
		}
	}

	private void ResetEvents(long now, bool all)
	{
		Step step = _m.Steps[Math.Min(S.Step, (byte)(_m.Steps.Length - 1))];
		if (all)
		{
			_evN = (_thingN = 0);
			_bonus = 0;
			_turn = 0;
			_lastEvent = -1;
			EventsTotal = 0;
			_was.Clear();
			_speed.Clear();
			_asked.Clear();
		}
		_born.Clear();
		_spot.Clear();
		_salvo = 0;
		_prey = 0;
		_w.Prey = 0;
		_campNext = now + 20000;
		_events = 0;
		S.Side = 0;
		S.SideLeft = 0;
		S.Things.Clear();
		_w.Booms();
		_nextEvent = now + (_m.IsRace ? 11000 : ((step.Kind == StepKind.Escape) ? 2500 : 11000));
	}

	private V3 Lead(Crew c, float seconds)
	{
		_speed.TryGetValue(c.Id, out var value);
		return new V3(c.Pos.X + value.X * seconds, c.Pos.Y + value.Y * seconds, c.Pos.Z);
	}

	private void Direct(long now, float dt, Step s, List<Crew> alive, List<Crew> crew)
	{
		foreach (Crew item in crew)
		{
			if (item.Dead)
			{
				_born[item.Id] = now;
			}
			_speed.TryGetValue(item.Id, out var value);
			if (_was.TryGetValue(item.Id, out var value2) && dt > 0.001f)
			{
				float num = (item.Pos.X - value2.X) / dt;
				float num2 = (item.Pos.Y - value2.Y) / dt;
				float num3 = Math.Min(1f, dt * 2.5f);
				value = ((!(num * num + num2 * num2 < 40000f)) ? default(V3) : new V3(value.X + (num - value.X) * num3, value.Y + (num2 - value.Y) * num3, 0f));
			}
			_speed[item.Id] = value;
			_was[item.Id] = item.Pos;
		}
		foreach (V3 item2 in _w.Booms())
		{
			Tell(EvKind.Boom, 0, 0, item2);
		}
		if (_prey != 0)
		{
			int num4 = crew.FindIndex((Crew c) => c.Id == _prey);
			if (num4 < 0 || crew[num4].Dead)
			{
				_prey = 0;
				_w.Prey = 0;
			}
			else if (now > _preyEnd)
			{
				_prey = 0;
				_w.Prey = 0;
				if (S.Lives < 250)
				{
					S.Lives++;
				}
				Say(13);
			}
		}
		if (S.Side > 0)
		{
			int num5 = _sideFrom - _w.Kills.Values.Sum();
			S.SideLeft = (byte)Math.Max(0L, Math.Min(255L, (_sideEnd - now) / 1000));
			if (num5 <= 0)
			{
				S.Side = 0;
				_bonus = Math.Min(3, _bonus + 1);
				if (S.Lives < 250)
				{
					S.Lives++;
				}
				Say(9);
			}
			else if (now > _sideEnd)
			{
				S.Side = 0;
				Say(10);
			}
			else
			{
				S.Side = (byte)Math.Min(255, num5);
			}
		}
		foreach (Thing t in S.Things.ToList())
		{
			if (t.Kind == 2)
			{
				int num6 = alive.FindIndex((Crew c) => Flat(c.Pos, t.Pos) < 3.5f && Math.Abs(c.Pos.Z - t.Pos.Z) < 5f);
				if (num6 >= 0)
				{
					S.Things.Remove(t);
					if (S.Lives < 250)
					{
						S.Lives++;
					}
					Tell(EvKind.Crate, 0, alive[num6].Id, t.Pos);
				}
				else if (now - t.Born > 60000)
				{
					S.Things.Remove(t);
					_changed = true;
				}
			}
			else
			{
				if (!_m.IsRace || now - t.Born <= 1500)
				{
					continue;
				}
				for (int num7 = 0; num7 < _m.Rivals; num7++)
				{
					if (_w.RivalPos(num7, out var pos) && !(Dist(pos, t.Pos) > 9f))
					{
						S.Things.Remove(t);
						_w.RivalHit(num7);
						Tell(EvKind.Boom, 0, 1, t.Pos);
						break;
					}
				}
			}
		}
		alive = alive.Where((Crew c) => !_born.TryGetValue(c.Id, out var at0) || now - at0 > 9000).ToList();
		Camp(now, s, alive);
		if (_salvo > 0 && now >= _salvoAt)
		{
			_salvo--;
			_salvoAt = now + 2300;
			int num8 = alive.FindIndex((Crew c) => c.Id == _salvoWho);
			if (num8 < 0 && alive.Count > 0)
			{
				num8 = 0;
			}
			if (num8 < 0)
			{
				_salvo = 0;
			}
			else
			{
				_salvoWho = alive[num8].Id;
				Volley(alive[num8], _salvoLead, (_salvo != 0) ? 2 : 0);
			}
		}
		if (now >= _nextEvent && alive.Count != 0)
		{
			float num9;
			if (S.Level != 0)
			{
				num9 = ((S.Level == 1) ? 0.8f : 0.6f);
			}
			else
			{
				num9 = 1f;
			}
			_nextEvent = now + (long)((float)(_m.IsRace ? (10000 + _rnd.Next(6000)) : ((s.Kind == StepKind.Escape) ? 4500 : (13000 + _rnd.Next(8000)))) * num9);
			if (_m.IsRace ? RaceEvent(now, alive) : StepEvent(now, s, alive, crew))
			{
				_events++;
				EventsTotal++;
			}
		}
	}

	private int Pick(params int[] from)
	{
		int[] array = from.Where((int x) => x != _lastEvent).ToArray();
		if (array.Length == 0)
		{
			array = from;
		}
		return _lastEvent = array[_rnd.Next(array.Length)];
	}

	private void Camp(long now, Step s, List<Crew> alive)
	{
		if (_m.IsRace || now < _campNext || (s.Quiet && !S.Alarm) || (s.Kind != StepKind.Kill && s.Kind != StepKind.Waves) || _w.FoesAlive < 3)
		{
			if (_m.IsRace || _w.FoesAlive < 3)
			{
				_spot.Clear();
			}
			return;
		}
		foreach (Crew item in alive)
		{
			if (!_spot.TryGetValue(item.Id, out var value) || Flat(value, item.Pos) > 6f)
			{
				_spot[item.Id] = item.Pos;
				_spotAt[item.Id] = now;
			}
			else if (now - _spotAt[item.Id] >= 14000)
			{
				_spotAt[item.Id] = now;
				_campNext = now + 16000;
				ShellOn(item, 0f, 12);
				break;
			}
		}
	}

	private bool ShellOn(Crew c, float lead, byte news = 1)
	{
		Volley(c, lead, 0);
		if (_salvo == 0)
		{
			_salvo = ((_m.IsRace || _m.Steps[S.Step].Kind == StepKind.Escape) ? 1 : ((S.Level > 0) ? 3 : 2));
			_salvoWho = c.Id;
			_salvoLead = lead;
			_salvoAt = _last + 2300;
		}
		Say(news);
		return true;
	}

	private void Volley(Crew c, float lead, int still)
	{
		_speed.TryGetValue(c.Id, out var value);
		bool flag = value.X * value.X + value.Y * value.Y > 16f;
		double num = (flag ? Math.Atan2(value.Y, value.X) : (_rnd.NextDouble() * Math.PI * 2.0));
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		int num2 = (flag ? 1 : still);
		Tell(EvKind.Shells, (byte)(num2 | ((int)(num / (Math.PI * 2.0) * 64.0) % 64 << 2)), c.Id, flag ? Lead(c, lead) : c.Pos);
	}

	private bool Flak(Crew c)
	{
		Tell(EvKind.Shells, 0, c.Id, Lead(c, 3.2f));
		Say(14);
		return true;
	}

	private bool RaceEvent(long now, List<Crew> crew)
	{
		List<Racer> list = S.Racers.Where((Racer r) => r.Id < 201 && r.Ms == 0 && crew.Any((Crew c) => c.Id == r.Id && !c.Dead)).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		int num = Pick(0, 0, 1, 2, 2, 3);
		if (num == 1 && _w.FoesAlive < 5)
		{
			_w.SpawnChase(_m.Gang, 0u, 2, Tough(0));
			Say(2);
			return true;
		}
		if (num == 3 && _w.FoesAlive < 5 && !_m.Air)
		{
			_w.SpawnAir(_m.Gang, Tough(0));
			Say(7);
			return true;
		}
		if (num == 2)
		{
			for (int num2 = S.Racers.Count - 1; num2 > 0; num2--)
			{
				Racer racer = S.Racers[num2];
				if (racer.Id >= 201 && racer.Ms <= 0)
				{
					Racer front = S.Racers.Take(num2).LastOrDefault((Racer x) => x.Id < 201 && x.Ms == 0);
					int num3 = ((front == null) ? (-1) : crew.FindIndex((Crew c) => c.Id == front.Id));
					if (num3 >= 0)
					{
						Tell(EvKind.Rocket, racer.Id, front.Id, crew[num3].Pos);
						return true;
					}
				}
			}
		}
		Racer pick = list[_turn++ % list.Count];
		return ShellOn(crew.First((Crew c) => c.Id == pick.Id), 3.4f, 1);
	}

	private bool StepEvent(long now, Step s, List<Crew> alive, List<Crew> crew)
	{
		Crew c = alive[_turn++ % alive.Count];
		int foesAlive = _w.FoesAlive;
		bool flag = foesAlive <= 14;
		switch (s.Kind)
		{
		case StepKind.LoseCops:
			return false;
		case StepKind.Escape:
			return ShellOn(c, 3.2f, 1);
		case StepKind.GoTo:
			if (_events < 2 && Flat(c.Pos, S.Target) > 300f)
			{
				_w.SpawnChase(_m.Gang, 0u, 3, Tough(s.Level));
				Say(2);
				return true;
			}
			if (Flat(c.Pos, S.Target) > 150f)
			{
				return ShellOn(c, 3.2f, 1);
			}
			return false;
		case StepKind.Chase:
		{
			if (_spawned && Pick(0, 1) == 0 && _w.RunnerPos(out var pos))
			{
				Put(1, pos, now);
				Say(11);
				return true;
			}
			return ShellOn(c, 3.2f, 1);
		}
		case StepKind.Bomb:
			if (S.Progress != 0)
			{
				return Flak(c);
			}
			return false;
		case StepKind.Car:
			if (S.Progress == 0)
			{
				return false;
			}
			if (s.AirOnly || s.Land)
			{
				return Flak(c);
			}
			if (flag && Pick(0, 1) == 0)
			{
				_w.SpawnBomber(_m.Gang, Tough(s.Level));
				Say(4);
				return true;
			}
			return ShellOn(c, 3.2f, 1);
		default:
			if (s.Quiet && !S.Alarm)
			{
				return false;
			}
			if (s.Kind == StepKind.Kill && (foesAlive < 3 || _events >= 4 + S.Level))
			{
				return false;
			}
			if (s.Kind == StepKind.Waves && (!_spawned || foesAlive < 3))
			{
				return false;
			}
			switch (Pick(0, 1, 2, 3, 4, 5, 6, 7, 8, 9))
			{
			case 7:
				Tell(EvKind.Fire, 0, c.Id, Lead(c, 2f));
				return true;
			case 8:
				if (Night)
				{
					Tell(EvKind.Blackout, 0, 0, c.Pos);
					return true;
				}
				break;
			case 9:
				if (_prey == 0 && foesAlive >= 3)
				{
					_prey = c.Id;
					_w.Prey = _prey;
					_preyEnd = now + 22000;
					Tell(EvKind.Prey, 0, _prey, c.Pos);
					return true;
				}
				break;
			case 1:
				if (flag)
				{
					_w.SpawnChase(_m.Gang, 0u, 3, Tough(s.Level));
					Say(2);
					return true;
				}
				break;
			case 2:
				if (flag)
				{
					_w.SpawnSniper(_m.Gang, (s.Kind == StepKind.Survive) ? c.Pos : S.Target, Tough(s.Level));
					Say(3);
					return true;
				}
				break;
			case 3:
				if (flag)
				{
					_w.SpawnBomber(_m.Gang, Tough(s.Level));
					Say(4);
					return true;
				}
				break;
			case 4:
				if (!S.Things.Any((Thing t) => t.Kind == 2))
				{
					double num = _rnd.NextDouble() * Math.PI * 2.0;
					V3 p = new V3(c.Pos.X + (float)Math.Cos(num) * 24f, c.Pos.Y + (float)Math.Sin(num) * 24f, c.Pos.Z);
					_w.SafeSpot(ref p);
					Put(2, p, now);
					Say(5);
					return true;
				}
				break;
			case 5:
				if (S.Side <= 0 && foesAlive >= 4)
				{
					int num2 = Math.Min(foesAlive, 2 + crew.Count * 2);
					_sideFrom = _w.Kills.Values.Sum() + num2;
					_sideEnd = now + 35000;
					S.Side = (byte)num2;
					S.SideLeft = 35;
					Say(8);
					return true;
				}
				break;
			case 6:
				if (flag && S.Level + s.Level >= 1)
				{
					_w.SpawnFoes(_m.Gang, (s.Kind == StepKind.Survive) ? c.Pos : S.Target, 1, Tough(s.Level), boss: true, quiet: false);
					Say(6);
					return true;
				}
				break;
			}
			return ShellOn(c, 2.5f, 1);
		}
	}

	public void Ask(byte from, byte what, byte arg, long now, V3 pos)
	{
		if (S.Phase != Phase.Playing)
		{
			return;
		}
		switch (what)
		{
		case 23:
		{
			Thing thing = S.Things.FirstOrDefault((Thing x) => x.Id == arg && x.Kind == 1);
			if (thing != null)
			{
				S.Things.Remove(thing);
				Tell(EvKind.Boom, from, 1, thing.Pos);
			}
			return;
		}
		case 24:
		{
			if (_m.Steps[S.Step].Kind != StepKind.Bomb || _carWait || _carAt == 0L || S.Progress == 0 || now - _lastDrop < 900)
			{
				return;
			}
			_lastDrop = now;
			if (_w.CarInfo(S.Car, out var at3, out var _, out var driven) && driven)
			{
				V3 v = S.Spots.OrderBy((V3 p) => Flat(p, at3)).First();
				V3 v2 = Missions.Fall(at3, _carVel, v.Z, out var seconds);
				_drops.Add(new Drop
				{
					At = v2,
					Due = now + (long)(seconds * 1000f)
				});
				Tell(EvKind.Drop, from, (byte)(seconds * 10f), v2);
			}
			return;
		}
		}
		int num = S.Racers.FindIndex((Racer r) => r.Id == from);
		if (!_m.IsRace || num < 0 || S.Racers[num].Ms > 0 || (_asked.TryGetValue(from, out var value) && now - value < 1000))
		{
			return;
		}
		_asked[from] = now;
		switch (what)
		{
		case 22:
			Put(1, pos, now);
			break;
		case 21:
		{
			Tell(EvKind.Emp, from, 0, pos);
			for (int num2 = 0; num2 < _m.Rivals; num2++)
			{
				_w.RivalHit(num2);
			}
			break;
		}
		case 20:
		{
			Racer racer = S.Racers.Take(num).LastOrDefault((Racer r) => r.Ms == 0) ?? S.Racers.Skip(num + 1).FirstOrDefault((Racer r) => r.Ms == 0);
			if (racer == null)
			{
				break;
			}
			V3 pos2;
			if (racer.Id >= 201)
			{
				int index = racer.Id - 201;
				if (!_w.RivalPos(index, out pos2))
				{
					break;
				}
				_w.RivalHit(index);
			}
			else if (!_was.TryGetValue(racer.Id, out pos2))
			{
				break;
			}
			Tell(EvKind.Rocket, from, racer.Id, pos2);
			break;
		}
		}
	}

	public Brain(IMissionWorld w)
	{
		_w = w;
	}

	private static float Dist(V3 a, V3 b)
	{
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	private static float Flat(V3 a, V3 b)
	{
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	private int Scaled(int n)
	{
		return (int)Math.Round((double)n * (1.0 + 0.35 * (double)(int)S.Level));
	}

	private int Tough(int l)
	{
		return Math.Min(3, l + S.Level);
	}

	public bool Start(int id, long now, List<Crew> crew, int level = 0)
	{
		Mission m = Missions.Get(id);
		if (m == null || S.Active || crew.Count == 0)
		{
			return false;
		}
		level = Math.Max(0, Math.Min(2, level));
		_w.Clean();
		_w.Difficulty = level;
		_w.Plan = m;
		_w.Ambience(m.Hour, m.Weather);
		byte run = (byte)(S.Run + 1);
		_m = m;
		_dead.Clear();
		_spawned = false;
		_rally = !m.StartRoad;
		_snapFrom = 0L;
		S = new MissionState
		{
			Mission = m.Id,
			Run = run,
			Phase = Phase.Intro,
			Level = (byte)level,
			Lives = (byte)(m.IsRace ? ((uint)(3 + crew.Count * 10)) : (level switch
			{
				1 => (uint)(2 + crew.Count), 
				0 => (uint)(3 + crew.Count * 2), 
				_ => (uint)crew.Count, 
			})),
			Rally = m.Start,
			Target = m.Start,
			NoCops = true,
			Radius = 10f
		};
		_at = m.Steps.Select((Step s) => s.At).ToArray();
		_atSnapped = m.Steps.Select((Step s) => !s.Road).ToArray();
		_heads = new float[_at.Length];
		_route = (m.IsRace ? ((V3[])m.Route.Clone()) : new V3[0]);
		_snapped = _route.Select((V3 x) => m.Free).ToArray();
		if (m.IsRace)
		{
			foreach (Crew item in crew)
			{
				S.Racers.Add(new Racer
				{
					Id = item.Id,
					Next = 1
				});
			}
		}
		for (int num = 0; num < m.Rivals; num++)
		{
			S.Racers.Add(new Racer
			{
				Id = (byte)(201 + num),
				Next = 1
			});
		}
		_loud = false;
		S.Count = byte.MaxValue;
		_began = (_last = now);
		_goAt = 0L;
		_changed = true;
		ResetEvents(now, all: true);
		return true;
	}

	public void Cancel(long now)
	{
		if (S.Active)
		{
			End(now, Why.Cancelled);
		}
	}

	public MissionState Tick(long now, List<Crew> crew)
	{
		float dt = Math.Min(1f, (float)(now - _last) / 1000f);
		_last = now;
		if (S.Phase == Phase.Intro)
		{
			Intro(now, crew);
		}
		else if (S.Phase == Phase.Playing)
		{
			Play(now, dt, crew);
		}
		else if (S.Phase != Phase.Idle && now > _endAt)
		{
			_w.Clean();
			S = new MissionState
			{
				Run = S.Run
			};
			_changed = true;
		}
		if (!_changed && now - _stateSent < (Busy ? 200 : 1000))
		{
			return null;
		}
		_stateSent = now;
		_changed = false;
		S.Seq = ++_seq;
		S.At = now;
		return S;
	}

	private void Intro(long now, List<Crew> crew)
	{
		if (_goAt == 0L)
		{
			if (_snapFrom == 0L)
			{
				_snapFrom = now;
			}
			bool flag = now - _snapFrom > 1500;
			float heading;
			if (!_rally)
			{
				bool flag2 = _w.Snap(ref S.Rally, out heading);
				if (flag2)
				{
					S.Target = S.Rally;
				}
				if (flag2 | flag)
				{
					_rally = true;
					_snapFrom = now;
				}
				return;
			}
			int num = Array.IndexOf(_atSnapped, value: false);
			if (num >= 0)
			{
				V3 at = _m.Steps[num].At;
				bool flag2 = _w.Snap(ref _at[num], out heading);
				if (!(flag2 | flag))
				{
					return;
				}
				for (int i = 0; i < _at.Length; i++)
				{
					if (Dist(_m.Steps[i].At, at) < 1f)
					{
						_at[i] = _at[num];
						_atSnapped[i] = true;
						if (flag2)
						{
							_heads[i] = heading;
						}
					}
				}
				_snapFrom = now;
				return;
			}
			num = Array.IndexOf(_snapped, value: false);
			if (num >= 0)
			{
				bool flag2 = _w.Snap(ref _route[num], out heading);
				if (flag2 | flag)
				{
					_snapped[num] = true;
					_snapFrom = now;
					if (flag2 && num == 0)
					{
						S.Heading = heading;
					}
				}
				return;
			}
		}
		if (_goAt == 0L)
		{
			if (_m.IsRace)
			{
				S.Rally = _route[0];
				S.Route = _route;
				if (_m.Free)
				{
					S.Heading = (float)(Math.Atan2(0f - (_route[1].X - _route[0].X), _route[1].Y - _route[0].Y) * 180.0 / Math.PI);
				}
				if (Math.Abs(Math.IEEERemainder(Math.Atan2(0f - (_route[1].X - _route[0].X), _route[1].Y - _route[0].Y) * 180.0 / Math.PI - (double)S.Heading, 360.0)) > 90.0)
				{
					S.Heading = (S.Heading + 180f) % 360f;
				}
			}
			_goAt = -1L;
			_began = now;
			S.Arrived = true;
			_changed = true;
		}
		if (_goAt == -1)
		{
			bool flag3 = crew.Count > 0 && crew.All((Crew c) => !c.Dead && Flat(c.Pos, S.Rally) < 80f);
			if (now - _began < 5000 || (!flag3 && now - _began < 30000))
			{
				return;
			}
			_goAt = now + (_m.IsRace ? 6000 : 3000);
			_changed = true;
			V3 p = S.Rally;
			float heading = S.Heading;
			if (!_m.IsRace)
			{
				if (!_w.Snap(ref p, out heading))
				{
					p = S.Rally;
					heading = 0f;
				}
				S.Car = _w.Cars(p, heading, _m.CarModel, Math.Max(1, (crew.Count + 3) / 4));
			}
			else if (_m.Rivals > 0)
			{
				_w.SpawnRivals(S.Rally, S.Heading, S.Racers.Count - _m.Rivals, _m.Rivals, _m.CarModel, _route);
			}
		}
		int num2 = (int)Math.Ceiling((double)(_goAt - now) / 1000.0);
		if (num2 != S.Count)
		{
			S.Count = (byte)Math.Max(0, num2);
			_changed = true;
		}
		if (now >= _goAt)
		{
			S.Phase = Phase.Playing;
			S.Count = byte.MaxValue;
			_began = now;
			S.Step = 0;
			Enter(now, crew);
			for (int num3 = 0; num3 < _m.Rivals; num3++)
			{
				_w.RivalTo(num3, 1);
			}
		}
	}

	private void Enter(long now, List<Crew> crew)
	{
		Step step = _m.Steps[S.Step];
		_stepAt = now;
		_progress = 0f;
		_mid = false;
		_spawned = false;
		_chased = 0;
		_carGone = 0L;
		_firstFinish = 0L;
		_nextHelp = now + 120000;
		_changed = true;
		S.Target = _at[S.Step];
		S.Radius = step.Radius;
		S.Progress = 0;
		S.Wave = 0;
		S.NoCops = step.NoCops;
		S.Left = 0;
		S.Mask = 0;
		S.Spots = new V3[0];
		S.Alarm = false;
		ResetEvents(now, all: false);
		_farSince = 0L;
		_nextTry = 0L;
		_nextStar = now + 15000;
		S.Fuse = 0;
		_fuse = 0f;
		_carAt = 0L;
		_carWait = false;
		_drops.Clear();
		_ms = 99f;
		_carVel = default;
		_lastDrop = 0L;
		if (step.Here)
		{
			S.Target = (_at[S.Step] = _last2);
		}
		if (step.Model != "" && step.Drives)
		{
			bool flag = step.CarAt.X == 0f && step.CarAt.Y == 0f && crew.Count > 0;
			_carSpot = (flag ? crew[0].Pos : step.CarAt);
			_carTurn = step.CarHeading;
			_waitFrom = now;
			_carWait = true;
			S.Car = 0u;
			S.CarHealth = 100;
			S.Target = _carSpot;
			S.Rally = _carSpot;
			if (flag || Flat(crew[0].Pos, _carSpot) < 150f)
			{
				Bring(step);
			}
		}
		if (step.Kind == StepKind.Bomb)
		{
			S.Spots = (V3[])step.Points.Clone();
		}
		if (step.Guest == "" || step.Kind != StepKind.Car)
		{
			_w.Guest(step.Guest, (step.Kind == StepKind.Points) ? step.Points[0] : S.Target);
		}
		if (step.Kind == StepKind.Points)
		{
			S.Spots = (V3[])step.Points.Clone();
			_hold = new float[S.Spots.Length];
			for (int i = 0; i < S.Spots.Length; i++)
			{
				_w.SafeSpot(ref S.Spots[i]);
			}
			S.Target = S.Spots[0];
		}
		if (step.Kind == StepKind.LoseCops || step.Kind == StepKind.Survive)
		{
			S.Target = default;
		}
		else if (step.Kind != StepKind.Race && !step.Drives && step.Kind != StepKind.Escape && step.Kind != StepKind.Chase)
		{
			S.Rally = S.Target;
		}
		if (step.Kind == StepKind.Kill)
		{
			_w.SpawnFoes(_m.Gang, S.Target, Scaled(step.Foes + step.PerPlayer * crew.Count), Tough(step.Level), step.Boss, step.Quiet);
			_spawned = true;
		}
		if (step.Kind == StepKind.Waves)
		{
			_nextWave = now + 10000;
		}
		if (step.Drives)
		{
			_nextChase = long.MaxValue;
		}
	}

	private void Bring(Step s)
	{
		_carWait = false;
		float heading = _carTurn;
		if (!s.Raw)
		{
			_w.Snap(ref _carSpot, out heading);
		}
		S.Car = _w.Cars(_carSpot, heading, s.Model, 1);
		_changed = true;
		if (s.Auto)
		{
			_w.Autopilot(S.Car, _at[S.Step]);
		}
		if (s.Guest != "")
		{
			_w.Board(S.Car, s.Guest);
		}
	}

	private void Lost(long now, Why why, List<Crew> crew)
	{
		int num = S.Step;
		while (num >= 0 && (!_m.Steps[num].Drives || !(_m.Steps[num].Model != "")))
		{
			num--;
		}
		if (num < 0 || S.Lives <= 2)
		{
			End(now, why);
			return;
		}
		S.Lives -= 2;
		if (S.Deaths < byte.MaxValue)
		{
			S.Deaths++;
		}
		S.Step = (byte)num;
		Enter(now, crew);
		if (_m.Steps[num].CarAt.X != 0f || _m.Steps[num].CarAt.Y != 0f)
		{
			S.Recall++;
		}
		Say(15);
	}

	private void Done(long now, List<Crew> crew)
	{
		Step step = _m.Steps[S.Step];
		if (step.Quiet && S.Alarm)
		{
			_loud = true;
		}
		if (step.Stars > 0 && step.Kind != StepKind.Race && step.Kind != StepKind.Survive)
		{
			_w.SetWanted(step.Stars);
		}
		_last2 = S.Target;
		if (S.Step + 1 < _m.Steps.Length)
		{
			S.Step++;
			Enter(now, crew);
		}
		else
		{
			End(now, Why.None);
		}
	}

	private void End(long now, Why why)
	{
		StepKind kind = _m.Steps[S.Step].Kind;
		int num = _m.Reward;
		if (_m.Steps[S.Step].Count == 0 && kind == StepKind.Waves)
		{
			num = _m.Reward * Math.Max(0, S.Wave - 1);
			if (why == Why.Lives && S.Wave > 1)
			{
				why = Why.None;
			}
		}
		S.Ms = (int)Math.Max(0L, now - _began);
		num = (int)((double)num * ((S.Level == 0) ? 1.0 : ((S.Level == 1) ? 1.6 : 2.5)));
		if (why == Why.None)
		{
			int num2 = S.Racers.FindIndex((Racer r) => r.Id < 201 && r.Ms > 0);
			int val = ((S.Deaths == 0) ? 1 : 0) + ((S.Ms <= ((_m.Par > 0) ? _m.Par : 600) * 1000) ? 1 : 0) + ((!_loud) ? 1 : 0);
			S.Medal = (byte)(_m.IsRace ? Math.Max(0, 3 - num2) : Math.Max(1, val));
			if (!_m.IsRace && S.Medal == 3)
			{
				num += num / 4;
			}
		}
		if (_m.Id != 9)
		{
			num += num * _bonus / 10;
		}
		S.Side = 0;
		S.Things.Clear();
		S.Phase = ((why == Why.None) ? Phase.Won : Phase.Failed);
		S.Why = why;
		S.Reward = ((why == Why.None) ? num : 0);
		S.Foes = 0;
		S.Left = 0;
		S.Kills = (from k in (from k in _w.Kills
				where k.Key != 0 && k.Value > 0
				orderby k.Value descending
				select k).Take(8)
			select new KeyValuePair<byte, ushort>(k.Key, (ushort)Math.Min(60000, k.Value))).ToList();
		_endAt = now + 14000;
		_changed = true;
		_w.SetWanted(0);
		_w.Clean();
	}

	private void Play(long now, float dt, List<Crew> crew)
	{
		Step step = _m.Steps[S.Step];
		foreach (Crew item in crew)
		{
			if (!item.Dead)
			{
				_dead.Remove(item.Id);
			}
			else if (_dead.Add(item.Id))
			{
				if (S.Lives > 0)
				{
					S.Lives--;
				}
				if (S.Deaths < byte.MaxValue)
				{
					S.Deaths++;
				}
				_changed = true;
				if (S.Lives == 0)
				{
					End(now, Why.Lives);
					return;
				}
			}
		}
		S.Foes = (byte)Math.Min(255, _w.FoesAlive);
		S.Ms = (int)(now - _began);
		if (step.Seconds > 0 && step.Kind != StepKind.Rob && step.Kind != StepKind.Points)
		{
			long num = (long)step.Seconds * 1000L - (now - _stepAt);
			if (step.Kind == StepKind.Race && _firstFinish != 0L)
			{
				num = Math.Min(num, 60000 - (now - _firstFinish));
			}
			S.Left = (ushort)Math.Max(0L, num / 1000);
			if (num <= 0)
			{
				if (step.Kind == StepKind.Survive)
				{
					Done(now, crew);
					return;
				}
				if (step.Kind == StepKind.Race)
				{
					FinishRace(now);
					return;
				}
				Why why;
				if (step.Kind == StepKind.Escape)
				{
					why = Why.Blast;
				}
				else
				{
					why = ((step.Guest != "") ? Why.Hostage : Why.TimeUp);
				}
				End(now, why);
				return;
			}
		}
		List<Crew> list = crew.Where((Crew c) => !c.Dead).ToList();
		Direct(now, dt, step, list, crew);
		switch (step.Kind)
		{
		case StepKind.GoTo:
		{
			int num3 = Enumerable.Count(list, (Crew c) => Dist(c.Pos, S.Target) < S.Radius + 5f);
			S.Progress = (byte)((crew.Count != 0) ? ((uint)(num3 * 100 / crew.Count)) : 0u);
			if (list.Count > 0 && num3 == crew.Count)
			{
				Done(now, crew);
			}
			break;
		}
		case StepKind.Rob:
		{
			int num4 = Enumerable.Count(list, (Crew c) => Flat(c.Pos, S.Target) < S.Radius && Math.Abs(c.Pos.Z - S.Target.Z) < 4f);
			if (num4 > 0)
			{
				_progress += dt / (float)step.Seconds * (1f + 0.4f * (float)(num4 - 1));
			}
			S.Progress = (byte)Math.Min(100f, _progress * 100f);
			if (!_mid && step.MidFoes > 0 && _progress > 0.35f)
			{
				_mid = true;
				_w.SpawnFoes(_m.Gang, S.Target, Scaled(step.MidFoes + crew.Count), Tough(step.Level), boss: false, quiet: false);
			}
			if (_progress >= 1f)
			{
				Done(now, crew);
			}
			break;
		}
		case StepKind.LoseCops:
			if (now > _nextHelp && _w.Wanted > 0)
			{
				_nextHelp = now + 35000;
				_w.SetWanted(_w.Wanted - 1);
			}
			if (now - _stepAt > 6000 && _w.Wanted == 0)
			{
				Done(now, crew);
			}
			break;
		case StepKind.Points:
			PlayPoints(now, dt, step, list, crew);
			break;
		case StepKind.Escape:
			if (list.Count > 0 && list.All((Crew c) => Flat(c.Pos, S.Target) > S.Radius))
			{
				Done(now, crew);
			}
			break;
		case StepKind.Survive:
		{
			float num2 = (float)(now - _stepAt) / ((float)step.Seconds * 1000f);
			S.Wave = (byte)Math.Min(5, step.Stars + ((num2 > 0.5f) ? 1 : 0) + ((num2 > 0.75f) ? 1 : 0));
			if (now > _nextStar)
			{
				_nextStar = now + 12000;
				if (_w.Wanted < S.Wave)
				{
					_w.SetWanted(S.Wave);
				}
			}
			if (list.Count > 0)
			{
				S.Rally = list[0].Pos;
			}
			break;
		}
		case StepKind.Chase:
			PlayChase(now, step, list, crew);
			break;
		case StepKind.Kill:
			if (step.Quiet && !S.Alarm && _w.Alarm)
			{
				S.Alarm = true;
				_changed = true;
				if (step.MidFoes > 0)
				{
					_w.SpawnFoes(_m.Gang, S.Target, Scaled(step.MidFoes + crew.Count), Tough(step.Level), boss: false, quiet: false);
				}
			}
			if (_spawned && now - _stepAt > 3000 && _w.FoesAlive == 0)
			{
				Done(now, crew);
			}
			break;
		case StepKind.Car:
		case StepKind.Bomb:
			PlayCar(now, step, crew);
			break;
		case StepKind.Waves:
			PlayWaves(now, step, crew);
			break;
		case StepKind.Race:
			PlayRace(now, crew);
			break;
		}
	}

	private void PlayPoints(long now, float dt, Step s, List<Crew> alive, List<Crew> crew)
	{
		int num = S.Spots.Length;
		float num2 = 0f;
		Func<int, bool> func = (int i) => alive.Any((Crew c) => Flat(c.Pos, S.Spots[i]) < s.Radius && Math.Abs(c.Pos.Z - S.Spots[i].Z) < 5f);
		int num3 = (1 << num) - 1;
		if (s.Together && crew.Count >= num)
		{
			if (Enumerable.Range(0, num).All(func))
			{
				for (int num4 = 0; num4 < num; num4++)
				{
					_hold[num4] += dt / (float)s.Seconds;
				}
			}
			if (_hold[0] >= 1f)
			{
				S.Mask = (byte)num3;
			}
		}
		else
		{
			for (int num5 = 0; num5 < num; num5++)
			{
				if (((S.Mask >> num5) & 1) == 0 && func(num5) && (_hold[num5] += dt / (float)s.Seconds) >= 1f)
				{
					S.Mask |= (byte)(1 << num5);
					_changed = true;
				}
			}
		}
		for (int num6 = 0; num6 < num; num6++)
		{
			num2 += Math.Min(1f, _hold[num6]);
		}
		S.Progress = (byte)Math.Min(100f, num2 * 100f / (float)num);
		int num7 = Enumerable.Range(0, num).FirstOrDefault((int i) => ((S.Mask >> i) & 1) == 0);
		S.Target = S.Spots[num7];
		if (!_mid && s.MidFoes > 0 && S.Progress > 40)
		{
			_mid = true;
			_w.SpawnFoes(_m.Gang, S.Spots[num7], Scaled(s.MidFoes + crew.Count), Tough(s.Level), boss: false, quiet: false);
		}
		if (S.Mask == num3)
		{
			Done(now, crew);
		}
	}

	private void PlayChase(long now, Step s, List<Crew> alive, List<Crew> crew)
	{
		if (!_spawned)
		{
			if (now < _nextTry || alive.Count == 0)
			{
				return;
			}
			_nextTry = now + 700;
			if (!_w.SpawnRunner(_m.Gang, s.Model, Tough(s.Level)))
			{
				return;
			}
			_spawned = true;
			_changed = true;
			_nextChase = now + 12000;
		}
		if (!_w.RunnerPos(out var pos))
		{
			Done(now, crew);
			return;
		}
		S.Target = pos;
		if (now > _nextChase && _chased < s.Count)
		{
			_chased++;
			_nextChase = now + 30000;
			_w.SpawnChase(_m.Gang, 0u, s.Foes, Tough(s.Level));
		}
		if (alive.Count <= 0 || !alive.All((Crew c) => Flat(c.Pos, pos) > 400f))
		{
			_farSince = 0L;
		}
		else if (_farSince == 0L)
		{
			_farSince = now;
		}
		else if (now - _farSince > 25000)
		{
			End(now, Why.Escaped);
			return;
		}
		S.Left = (ushort)((_farSince == 0L) ? 0 : Math.Max(1L, (25000 - (now - _farSince)) / 1000));
	}

	private void PlayCar(long now, Step s, List<Crew> crew)
	{
		if (_carWait)
		{
			S.Target = (S.Rally = _carSpot);
			S.Progress = 0;
			if (crew.Count == 0 || (Flat(crew[0].Pos, _carSpot) > 150f && (now - _waitFrom <= 60000 || !crew.Any((Crew c) => !c.Dead && Flat(c.Pos, _carSpot) < 60f))))
			{
				return;
			}
			Bring(s);
		}
		if (!_w.CarInfo(S.Car, out var pos, out var health, out var driven))
		{
			if (_carGone == 0L)
			{
				_carGone = now;
			}
			else if (now - _carGone > 8000)
			{
				Lost(now, Why.CarLost, crew);
			}
			return;
		}
		driven |= s.Auto;
		_carGone = 0L;
		S.CarHealth = (byte)Math.Max(0f, Math.Min(100f, health * 100f));
		S.Rally = pos;
		if (health < 0.04f)
		{
			Lost(now, Why.CarLost, crew);
			return;
		}
		V3 v;
		if (driven)
		{
			v = ((s.Kind == StepKind.Bomb) ? S.Spots[Math.Max(0, Enumerable.Range(0, S.Spots.Length).FirstOrDefault((int i) => ((S.Mask >> i) & 1) == 0))] : _at[S.Step]);
		}
		else
		{
			v = pos;
		}
		if ((uint)S.Progress != (driven ? 1u : 0u))
		{
			S.Progress = (driven ? ((byte)1) : ((byte)0));
			_changed = true;
		}
		S.Target = v;
		if (driven)
		{
			if (_carAt == 0L)
			{
				_carAt = now;
				_carWas = pos;
				_fuseFrom = now + 14000;
			}
			else if (now - _carAt >= 500)
			{
				float num = (float)(now - _carAt) / 1000f;
				_ms = Flat(pos, _carWas) / num;
				_carVel = new V3((pos.X - _carWas.X) / num, (pos.Y - _carWas.Y) / num, 0f);
				_carAt = now;
				_carWas = pos;
				if (s.MinSpeed > 0f && now > _fuseFrom)
				{
					_fuse = Math.Max(0f, _fuse + ((_ms < s.MinSpeed) ? (num / 8f) : ((0f - num) / 14f)));
				}
				S.Fuse = (byte)Math.Min(100f, _fuse * 100f);
				if (_fuse >= 1f)
				{
					Tell(EvKind.Boom, 0, 0, pos);
					Lost(now, Why.Blast, crew);
					return;
				}
			}
		}
		if (s.Kind == StepKind.Bomb)
		{
			foreach (Drop item in _drops.Where((Drop x) => now >= x.Due).ToList())
			{
				_drops.Remove(item);
				for (int num2 = 0; num2 < S.Spots.Length; num2++)
				{
					if (((S.Mask >> num2) & 1) == 0 && Flat(S.Spots[num2], item.At) < s.Radius)
					{
						S.Mask |= (byte)(1 << num2);
						_changed = true;
					}
				}
			}
			if (S.Mask == (1 << S.Spots.Length) - 1)
			{
				Done(now, crew);
				return;
			}
		}
		if (driven && _nextChase == long.MaxValue)
		{
			_nextChase = now + 15000;
		}
		if (driven && now > _nextChase && _chased < s.Count && Flat(pos, v) > 350f)
		{
			_chased++;
			_nextChase = now + s.Every * 1000 * ((S.Level == 2) ? 7 : 10) / 10;
			if (s.AirOnly || (s.Air > 0 && _chased % 2 == 0 && _chased / 2 <= s.Air))
			{
				_w.SpawnAir(_m.Gang, Tough(s.Level));
			}
			else
			{
				_w.SpawnChase(_m.Gang, S.Car, s.Foes, Tough(s.Level));
			}
			if (crew.Count > 3 && !s.AirOnly)
			{
				_w.SpawnChase(_m.Gang, S.Car, s.Foes, Tough(s.Level));
			}
		}
		if (((s.Kind == StepKind.Car) & driven) && Flat(pos, _at[S.Step]) < s.Radius && (!s.Land || (_ms < 6f && Math.Abs(pos.Z - _at[S.Step].Z) < 9f)))
		{
			Done(now, crew);
		}
	}

	private void PlayWaves(long now, Step s, List<Crew> crew)
	{
		if (!_spawned)
		{
			S.Left = (ushort)Math.Max(0L, (_nextWave - now + 999) / 1000);
			if (now >= _nextWave)
			{
				S.Wave++;
				_spawned = true;
				_sinceLast = (int)(now - _began);
				_changed = true;
				S.Left = 0;
				int count = Math.Min(24, Scaled(s.Foes + s.PerPlayer * crew.Count + (S.Wave - 1) * 2));
				_w.SpawnFoes(_m.Gang, _at[S.Step], count, Tough(s.Level + (S.Wave - 1) / 2), S.Wave % 5 == 0, quiet: false);
			}
		}
		else if (now - _began - _sinceLast >= 2500 && _w.FoesAlive <= 0)
		{
			if (s.Count > 0 && S.Wave >= s.Count)
			{
				Done(now, crew);
				return;
			}
			if (S.Wave == 250)
			{
				End(now, Why.None);
				return;
			}
			_spawned = false;
			_nextWave = now + 15000;
			_changed = true;
		}
	}

	private void PlayRace(long now, List<Crew> crew)
	{
		Step step = _m.Steps[0];
		if (step.Stars > 0 && now > _nextStar)
		{
			_nextStar = now + 25000;
			if (_w.Wanted < step.Stars)
			{
				_w.SetWanted(step.Stars);
			}
		}
		foreach (Racer r in S.Racers)
		{
			if (r.Ms > 0)
			{
				continue;
			}
			bool flag;
			V3 pos;
			if (r.Id >= 201)
			{
				flag = _w.RivalPos(r.Id - 201, out pos);
			}
			else
			{
				int num = crew.FindIndex((Crew c) => c.Id == r.Id);
				flag = num >= 0;
				pos = (flag ? crew[num].Pos : default(V3));
			}
			if (!flag)
			{
				r.Gap = 99999f;
				continue;
			}
			r.Gap = (_m.Air ? Dist(pos, _route[r.Next]) : Flat(pos, _route[r.Next]));
			if (r.Gap > _m.Ring)
			{
				continue;
			}
			r.Next++;
			_changed = true;
			if (r.Next >= _route.Length)
			{
				r.Next = (byte)_route.Length;
				r.Ms = Math.Max(1, (int)(now - _began));
				r.Gap = 0f;
				if (_firstFinish == 0L)
				{
					_firstFinish = now;
				}
			}
			else
			{
				r.Gap = Flat(pos, _route[r.Next]);
				if (r.Id >= 201)
				{
					_w.RivalTo(r.Id - 201, r.Next);
				}
			}
		}
		S.Racers = (from racer in S.Racers
			orderby racer.Ms == 0, racer.Ms, racer.Next descending, racer.Gap
			select racer).ToList();
		if (!S.Racers.Where((Racer racer) => racer.Id < 201 && racer.Ms == 0 && crew.Any((Crew c) => c.Id == racer.Id)).Any())
		{
			FinishRace(now);
		}
	}

	private void FinishRace(long now)
	{
		bool flag = S.Racers.Count > 0 && S.Racers[0].Id >= 201;
		Why why;
		if (S.Racers.Any((Racer r) => r.Ms > 0 && r.Id < 201))
		{
			why = ((_m.Story & flag) ? Why.RivalWon : Why.None);
		}
		else
		{
			why = ((flag && S.Racers[0].Ms > 0) ? Why.RivalWon : Why.TimeUp);
		}
		End(now, why);
	}
}
