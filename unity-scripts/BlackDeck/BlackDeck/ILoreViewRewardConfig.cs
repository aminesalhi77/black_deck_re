using System.Collections.Generic;

namespace BlackDeck;

public interface ILoreViewRewardConfig
{
	int Rank { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }
}
