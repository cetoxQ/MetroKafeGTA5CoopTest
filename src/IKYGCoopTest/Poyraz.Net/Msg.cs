namespace Poyraz.Net;

public enum Msg : byte
{
	Discover = 1,
	Announce,
	Hello,
	Welcome,
	Reject,
	Bye,
	Ping,
	Pong,
	Ack,
	Reliable,
	Player,
	Vehicle,
	PlayerLook,
	VehicleLook,
	Roster,
	World,
	Npc,
	Projectile,
	Check,
	CheckResult,
	Mission
}
