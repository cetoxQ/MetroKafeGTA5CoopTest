using System.Collections.Generic;

namespace Poyraz.Net;

public interface IMissionWorld
{
	bool Alarm { get; }

	int Difficulty { set; }

	Mission Plan { set; }

	byte Prey { set; }

	int FoesAlive { get; }

	int Wanted { get; }

	Dictionary<byte, int> Kills { get; }

	bool Snap(ref V3 p, out float heading);

	uint Cars(V3 near, float heading, string model, int count);

	bool CarInfo(uint id, out V3 pos, out float health, out bool driven);

	void SpawnFoes(string gang, V3 around, int count, int level, bool boss, bool quiet);

	void SafeSpot(ref V3 p);

	bool SpawnRunner(string gang, string model, int level);

	bool RunnerPos(out V3 pos);

	void Autopilot(uint car, V3 to);

	void SpawnAir(string gang, int level);

	void SpawnSniper(string gang, V3 around, int level);

	void SpawnBomber(string gang, int level);

	List<V3> Booms();

	void RivalHit(int index);

	void Guest(string model, V3 at);

	void Board(uint car, string model);

	void Ambience(int hour, string weather);

	void SpawnChase(string gang, uint car, int crew, int level);

	void SetWanted(int level);

	void SpawnRivals(V3 start, float heading, int firstSlot, int count, string model, V3[] route);

	bool RivalPos(int index, out V3 pos);

	void RivalTo(int index, int next);

	void Clean();
}
