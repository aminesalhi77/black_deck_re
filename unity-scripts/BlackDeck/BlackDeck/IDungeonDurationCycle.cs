using System;

namespace BlackDeck;

public interface IDungeonDurationCycle
{
	DateTime StartDate { get; }

	int Cycle { get; }

	int Duration { get; }

	DateTime CycleStart(DateTime now);

	(DateTime, DateTime) GetDataCycle(DateTime now);
}
