using System.Collections.Generic;

namespace BlackDeck;

public interface IDataPlayerRank
{
	int Stamina { get; }

	int StaminaRefill { get; }

	int Exp { get; }

	int ExpSum { get; }

	IDataLootConfig ProgressReward { get; }

	IReadOnlyList<IDataLootConfig> Rewards { get; }
}
