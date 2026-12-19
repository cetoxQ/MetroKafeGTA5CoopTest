using System;
using System.Linq;
using System.Net;
using System.Threading;

namespace Poyraz.Net;

public class Bot : IDisposable
{
	public const string NamePrefix = "BOT ";

	public readonly LanClient Net;

	private readonly Thread _t;

	private volatile bool _run = true;

	private readonly int _n;

	public Bot(IPEndPoint server, int n, string password = "")
	{
		_n = n;
		Net = new LanClient(server, "BOT " + n, password);
		Net.Start();
		_t = new Thread(Loop)
		{
			IsBackground = true
		};
		_t.Start();
	}

	public void Dispose()
	{
		_run = false;
		_t.Join(500);
		Net.Dispose();
	}

	private void Loop()
	{
		uint num = 0u;
		int num2 = 200;
		long num3 = 0L;
		while (_run)
		{
			Thread.Sleep(33);
			NetEvent result;
			while (Net.Events.TryDequeue(out result))
			{
				if (result.Type == Rel.Damage && num2 > 100)
				{
					num2 -= result.Amount;
					if (num2 <= 100)
					{
						num2 = 0;
						num3 = Net.Now + 5000;
						Net.Killed(result.From);
					}
				}
			}
			if (num2 == 0 && Net.Now > num3)
			{
				num2 = 200;
			}
			RosterEntry rosterEntry = Net.Roster().FirstOrDefault((RosterEntry x) => !x.Name.StartsWith("BOT "));
			PlayerState playerState = ((rosterEntry == null) ? null : Net.Player(rosterEntry.Id));
			if (playerState != null)
			{
				double num4 = (double)Net.Now / 1000.0 * 3.5 / 5.0 + (double)_n * 1.6;
				float num5 = (float)Math.Cos(num4);
				float num6 = (float)Math.Sin(num4);
				bool flag = num2 == 0;
				LanClient net = Net;
				PlayerState playerState2 = new PlayerState();
				num = (playerState2.Seq = num + 1);
				playerState2.Model = (int)Joaat("a_m_y_hipster_01");
				playerState2.Pos = new V3(playerState.Pos.X + num5 * 5f, playerState.Pos.Y + num6 * 5f, playerState.Pos.Z);
				playerState2.Vel = (flag ? default(V3) : new V3((0f - num6) * 3.5f, num5 * 3.5f, 0f));
				playerState2.Heading = (float)(num4 * 180.0 / Math.PI % 360.0);
				playerState2.Health = (ushort)num2;
				playerState2.Weapon = Joaat("weapon_unarmed");
				playerState2.Flags = (flag ? PFlags.Dead : PFlags.None);
				playerState2.Seat = -2;
				net.Send(playerState2);
			}
		}
	}

	public static uint Joaat(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num += c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}
}
