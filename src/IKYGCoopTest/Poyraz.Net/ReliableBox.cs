using System;
using System.Collections.Generic;
using System.IO;

namespace Poyraz.Net;

public class ReliableBox
{
	private class Item
	{
		public byte[] Data;

		public long Next;

		public int Tries;
	}

	private readonly Dictionary<uint, Item> _out = new Dictionary<uint, Item>();

	private readonly HashSet<uint> _seen = new HashSet<uint>();

	private readonly Queue<uint> _seenOrder = new Queue<uint>();

	private uint _next = 1u;

	public byte[] Add(Rel type, Action<BinaryWriter> body, long now)
	{
		uint id = _next++;
		byte[] array = Proto.Make(Msg.Reliable, (BinaryWriter w) =>
		{
			w.Write(id);
			w.Write((byte)type);
			body(w);
		});
		_out[id] = new Item
		{
			Data = array,
			Next = now + 100
		};
		return array;
	}

	public void Acked(uint id)
	{
		_out.Remove(id);
	}

	public void ForgetSeen()
	{
		_seen.Clear();
		_seenOrder.Clear();
	}

	public bool FirstTime(uint id)
	{
		if (!_seen.Add(id))
		{
			return false;
		}
		_seenOrder.Enqueue(id);
		if (_seenOrder.Count > 512)
		{
			_seen.Remove(_seenOrder.Dequeue());
		}
		return true;
	}

	public void Resend(long now, Action<byte[]> send)
	{
		if (_out.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, Item> item in new List<KeyValuePair<uint, Item>>(_out))
		{
			if (now >= item.Value.Next)
			{
				if (++item.Value.Tries > 30)
				{
					_out.Remove(item.Key);
					continue;
				}
				item.Value.Next = now + 100;
				send(item.Value.Data);
			}
		}
	}
}
