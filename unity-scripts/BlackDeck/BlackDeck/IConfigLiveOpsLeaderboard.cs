using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigLiveOpsLeaderboard
{
	int MinPosition { get; }

	int MaxPosition { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }
}
