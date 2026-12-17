using System.Collections.Generic;

namespace BlackDeck;

public interface IDungeonConfig
{
	string Id { get; }

	int RankUnlock { get; }

	int InitialUnlock { get; }

	int UnlockGems { get; }

	int UnlockPeriod { get; }

	IReadOnlyList<IDataLootStage> DungeonParams { get; }

	string Icon { get; }

	string Image { get; }

	string Name { get; }

	string Description { get; }

	IReadOnlyList<IDungeonDurationCycle> DurationCycles { get; }
}
