using System;

namespace Poyraz.Net;

public class Motion
{
	public const int BlindMs = 250;

	private const int StopMs = 900;

	private VehicleState _s;

	private VehicleState _ref;

	private float _turn;

	public V3 Pos;

	public V3 Vel;

	public float Qx;

	public float Qy;

	public float Qz;

	public float Qw;

	public bool Blind;

	private bool _resting;

	public static float YawOf(float x, float y, float z, float w)
	{
		return (float)Math.Atan2(-2f * (x * y - w * z), 1f - 2f * (x * x + z * z));
	}

	public static float Diff(float to, float from)
	{
		return Wrap(to - from);
	}

	public V3 Spin(float x, float y, float z, float w, bool lean)
	{
		float num = (Blind ? 0f : _turn);
		if (!lean)
		{
			return new V3(0f, 0f, num + Clamp(Diff(YawOf(Qx, Qy, Qz, Qw), YawOf(x, y, z, w)) * 6f, 2.5f));
		}
		float num2 = (0f - Qw) * x + Qx * w - Qy * z + Qz * y;
		float num3 = (0f - Qw) * y + Qx * z + Qy * w - Qz * x;
		float num4 = (0f - Qw) * z - Qx * y + Qy * x + Qz * w;
		float num5 = ((Qw * w + Qx * x + Qy * y + Qz * z < 0f) ? (-12f) : 12f);
		return new V3(Clamp(num2 * num5, 4f), Clamp(num3 * num5, 4f), num + Clamp(num4 * num5, 4f));
	}

	public bool Rest(float flat, float yawErr, bool ambient)
	{
		yawErr = Math.Abs(yawErr);
		if (Math.Abs(_s.Vel.X) + Math.Abs(_s.Vel.Y) + Math.Abs(_s.Vel.Z) > 0.3f)
		{
			_resting = false;
		}
		else if (_resting)
		{
			_resting = flat < (ambient ? 1.8f : 0.6f) && yawErr < 0.35f;
		}
		else
		{
			_resting = flat < (ambient ? 0.9f : 0.25f) && yawErr < 0.12f;
		}
		return _resting;
	}

	private static float Wrap(float a)
	{
		while ((double)a > Math.PI)
		{
			a -= (float)Math.PI * 2f;
		}
		while ((double)a < -Math.PI)
		{
			a += (float)Math.PI * 2f;
		}
		return a;
	}

	public void Push(VehicleState s)
	{
		_s = s;
		if (_ref == null || _ref.Sender != s.Sender || s.At - _ref.At > 400 || s.At < _ref.At)
		{
			_ref = s;
			_turn = 0f;
			return;
		}
		float num = (float)(s.At - _ref.At) / 1000f;
		if (!(num < 0.05f))
		{
			float val = Wrap(YawOf(s.Qx, s.Qy, s.Qz, s.Qw) - YawOf(_ref.Qx, _ref.Qy, _ref.Qz, _ref.Qw)) / num;
			_turn += (Math.Max(-2.5f, Math.Min(2.5f, val)) - _turn) * 0.6f;
			_ref = s;
		}
	}

	public void Predict(long now)
	{
		long num = Math.Max(0L, now - _s.At);
		float num2 = (float)Math.Min(num, 250L) / 1000f;
		Blind = num > 250 && Math.Abs(_s.Vel.X) + Math.Abs(_s.Vel.Y) + Math.Abs(_s.Vel.Z) > 0.3f;
		float num3 = (Blind ? Math.Max(0f, 1f - (float)(num - 250) / 900f) : 1f);
		float num4 = _turn * num2;
		V3 v = Rotate(_s.Vel, num4 / 2f);
		V3 v2 = Rotate(_s.Vel, num4);
		Pos = new V3(_s.Pos.X + v.X * num2, _s.Pos.Y + v.Y * num2, _s.Pos.Z + v.Z * num2);
		Vel = new V3(v2.X * num3, v2.Y * num3, v2.Z * num3);
		float num5 = (float)Math.Sin(num4 / 2f);
		float num6 = (float)Math.Cos(num4 / 2f);
		Qx = num6 * _s.Qx - num5 * _s.Qy;
		Qy = num6 * _s.Qy + num5 * _s.Qx;
		Qz = num6 * _s.Qz + num5 * _s.Qw;
		Qw = num6 * _s.Qw - num5 * _s.Qz;
	}

	private static V3 Rotate(V3 v, float a)
	{
		float num = (float)Math.Cos(a);
		float num2 = (float)Math.Sin(a);
		return new V3(v.X * num - v.Y * num2, v.X * num2 + v.Y * num, v.Z);
	}

	public V3 Steer(V3 at, float yaw, bool ambient)
	{
		float num = 0f - (float)Math.Sin(yaw);
		float num2 = (float)Math.Cos(yaw);
		if (Blind)
		{
			float num3 = Vel.X * num + Vel.Y * num2;
			return new V3(num * num3, num2 * num3, Vel.Z);
		}
		float num4 = Pos.X - at.X;
		float num5 = Pos.Y - at.Y;
		float num6 = Pos.Z - at.Z;
		float num7 = (float)Math.Sqrt(Vel.X * Vel.X + Vel.Y * Vel.Y + Vel.Z * Vel.Z);
		float num8 = 3.5f * Math.Min(1f, (float)Math.Sqrt(num4 * num4 + num5 * num5) / 0.5f);
		float num9 = Clamp((num4 * num + num5 * num2) * num8, 3f + num7 * 0.2f);
		float num10 = Clamp((num4 * num2 - num5 * num) * num8, ambient ? (0.3f + num7 * 0.12f) : (2f + num7 * 0.2f));
		return new V3(Vel.X + num * num9 + num2 * num10, Vel.Y + num2 * num9 - num * num10, Vel.Z + Clamp(num6 * 3.5f, 3f + num7 * 0.2f));
	}

	private static float Clamp(float v, float max)
	{
		return Math.Max(0f - max, Math.Min(max, v));
	}
}
