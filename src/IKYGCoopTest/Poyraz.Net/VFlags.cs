using System;

namespace Poyraz.Net;

[Flags]
public enum VFlags : ushort
{
	None = 0,
	Driven = 1,
	Engine = 2,
	Lights = 4,
	HighBeam = 8,
	Siren = 0x10,
	Dead = 0x20,
	GearUp = 0x40,
	Ambient = 0x80,
	Gone = 0x100,
	Left = 0x200,
	Right = 0x400,
	Horn = 0x800
}
