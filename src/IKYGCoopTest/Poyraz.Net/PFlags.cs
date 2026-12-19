using System;

namespace Poyraz.Net;

[Flags]
public enum PFlags : ushort
{
	None = 0,
	Aiming = 1,
	Ragdoll = 2,
	Jumping = 4,
	Dead = 8,
	Reloading = 0x10,
	Ducking = 0x20,
	Climbing = 0x40,
	Entering = 0x80,
	Leads = 0x100
}
