using System;
using System.Collections.Generic;
using System.IO;

namespace Poyraz.Net;

public class MissionState
{
	public const byte FirstRival = 201;

	public uint Seq;

	public byte Mission;

	public byte Run;

	public byte Step;

	public byte Wave;

	public byte Foes;

	public byte Lives;

	public byte Progress;

	public byte CarHealth;

	public byte Count = byte.MaxValue;

	public Phase Phase;

	public Why Why;

	public V3 Target;

	public V3 Rally;

	public float Radius;

	public float Heading;

	public ushort Left;

	public uint Car;

	public int Reward;

	public int Ms;

	public bool NoCops;

	public bool Arrived;

	public bool Alarm;

	public byte Recall;

	public byte Level;

	public byte Mask;

	public byte Deaths;

	public byte Medal;

	public V3[] Spots = new V3[0];

	public byte Fuse;

	public byte Side;

	public byte SideLeft;

	public List<Ev> Events = new List<Ev>();

	public List<Thing> Things = new List<Thing>();

	public List<Racer> Racers = new List<Racer>();

	public List<KeyValuePair<byte, ushort>> Kills = new List<KeyValuePair<byte, ushort>>();

	public V3[] Route = new V3[0];

	public long At;

	public bool Active
	{
		get
		{
			if (Phase != Phase.Intro)
			{
				return Phase == Phase.Playing;
			}
			return true;
		}
	}

	public Mission Def => Missions.Get(Mission);

	public Step Now
	{
		get
		{
			Mission def = Def;
			if (def == null || Step >= def.Steps.Length)
			{
				return null;
			}
			return def.Steps[Step];
		}
	}

	public int PlaceOf(byte id)
	{
		return Racers.FindIndex((Racer r) => r.Id == id) + 1;
	}

	public void Write(BinaryWriter w)
	{
		w.Write(Seq);
		w.Write(Mission);
		w.Write(Run);
		w.Write(Step);
		w.Write(Wave);
		w.Write(Foes);
		w.Write(Lives);
		w.Write(Progress);
		w.Write(CarHealth);
		w.Write(Count);
		w.Write((byte)Phase);
		w.Write((byte)Why);
		w.Write(Target);
		w.Write(Rally);
		w.Write(Radius);
		w.Write(Heading);
		w.Write(Left);
		w.Write(Car);
		w.Write(Reward);
		w.Write(Ms);
		w.Write(NoCops);
		w.Write(Arrived);
		w.Write(Alarm);
		w.Write(Level);
		w.Write(Mask);
		w.Write(Deaths);
		w.Write(Medal);
		w.Write((byte)Spots.Length);
		V3[] spots = Spots;
		foreach (V3 v in spots)
		{
			w.Write(v);
		}
		w.Write(Fuse);
		w.Write(Side);
		w.Write(SideLeft);
		w.Write(Recall);
		w.Write((byte)Events.Count);
		foreach (Ev @event in Events)
		{
			w.Write(@event.N);
			w.Write((byte)@event.Kind);
			w.Write(@event.By);
			w.Write(@event.Who);
			w.Write(@event.Pos);
		}
		w.Write((byte)Things.Count);
		foreach (Thing thing in Things)
		{
			w.Write(thing.Id);
			w.Write(thing.Kind);
			w.Write(thing.Pos);
		}
		w.Write((byte)Racers.Count);
		foreach (Racer racer in Racers)
		{
			w.Write(racer.Id);
			w.Write(racer.Next);
			w.Write(racer.Ms);
		}
		w.Write((byte)Kills.Count);
		foreach (KeyValuePair<byte, ushort> kill in Kills)
		{
			w.Write(kill.Key);
			w.Write(kill.Value);
		}
		w.Write((byte)Route.Length);
		spots = Route;
		foreach (V3 v2 in spots)
		{
			w.Write(v2);
		}
	}

	public static MissionState Read(BinaryReader r)
	{
		MissionState missionState = new MissionState
		{
			Seq = r.ReadUInt32(),
			Mission = r.ReadByte(),
			Run = r.ReadByte(),
			Step = r.ReadByte(),
			Wave = r.ReadByte(),
			Foes = r.ReadByte(),
			Lives = r.ReadByte(),
			Progress = r.ReadByte(),
			CarHealth = r.ReadByte(),
			Count = r.ReadByte(),
			Phase = (Phase)r.ReadByte(),
			Why = (Why)r.ReadByte(),
			Target = r.ReadV3(),
			Rally = r.ReadV3(),
			Radius = r.ReadF(),
			Heading = r.ReadF(),
			Left = r.ReadUInt16(),
			Car = r.ReadUInt32(),
			Reward = r.ReadInt32(),
			Ms = r.ReadInt32(),
			NoCops = r.ReadBoolean(),
			Arrived = r.ReadBoolean(),
			Alarm = r.ReadBoolean(),
			Level = Math.Min((byte)2, r.ReadByte()),
			Mask = r.ReadByte(),
			Deaths = r.ReadByte(),
			Medal = Math.Min((byte)3, r.ReadByte())
		};
		missionState.Spots = new V3[Math.Min((byte)8, r.ReadByte())];
		for (int i = 0; i < missionState.Spots.Length; i++)
		{
			missionState.Spots[i] = r.ReadV3();
		}
		missionState.Fuse = r.ReadByte();
		missionState.Side = r.ReadByte();
		missionState.SideLeft = r.ReadByte();
		missionState.Recall = r.ReadByte();
		int num = r.ReadByte();
		for (int j = 0; j < num; j++)
		{
			missionState.Events.Add(new Ev
			{
				N = r.ReadByte(),
				Kind = (EvKind)r.ReadByte(),
				By = r.ReadByte(),
				Who = r.ReadByte(),
				Pos = r.ReadV3()
			});
		}
		num = r.ReadByte();
		for (int k = 0; k < num; k++)
		{
			missionState.Things.Add(new Thing
			{
				Id = r.ReadByte(),
				Kind = r.ReadByte(),
				Pos = r.ReadV3()
			});
		}
		if (missionState.Reward < 0 || missionState.Reward > 2000000)
		{
			throw new InvalidDataException("odul");
		}
		int num2 = r.ReadByte();
		for (int l = 0; l < num2; l++)
		{
			missionState.Racers.Add(new Racer
			{
				Id = r.ReadByte(),
				Next = r.ReadByte(),
				Ms = r.ReadInt32()
			});
		}
		num2 = r.ReadByte();
		for (int m = 0; m < num2; m++)
		{
			missionState.Kills.Add(new KeyValuePair<byte, ushort>(r.ReadByte(), r.ReadUInt16()));
		}
		missionState.Route = new V3[r.ReadByte()];
		for (int n = 0; n < missionState.Route.Length; n++)
		{
			missionState.Route[n] = r.ReadV3();
		}
		if (missionState.Phase != Phase.Idle && missionState.Now == null)
		{
			throw new InvalidDataException("gorev");
		}
		return missionState;
	}
}
