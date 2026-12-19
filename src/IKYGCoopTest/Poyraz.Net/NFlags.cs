using System;

namespace Poyraz.Net;

[Flags]
public enum NFlags : byte
{
	None = 0,
	Dead = 1,
	Ragdoll = 2,
	GettingUp = 4,
	Walk = 8,
	Run = 0x10,
	Sprint = 0x20,
	Aim = 0x40,
	Enter = 0x80
}
