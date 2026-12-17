using System.Collections.Generic;

namespace BlackDeck;

public interface IDataSummonItem
{
	ConfigEnums.SummonRarityType Rarity { get; }

	IReadOnlyList<ISummonIndex> IndexWeights { get; }

	float FirstCycleMultiplier { get; }

	float WeightsSum { get; }

	IReadOnlyList<string> Cards { get; }

	int GetFirstCycleIndex(IGameRandom random);

	int GetRandomIndex(IGameRandom random);

	float GetChance();
}
