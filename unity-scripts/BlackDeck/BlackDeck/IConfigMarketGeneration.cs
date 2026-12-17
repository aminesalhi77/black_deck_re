using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMarketGeneration
{
	string Id { get; }

	int MinSLot { get; }

	int MaxSlot { get; }

	int Weight { get; }

	bool IsUnique { get; }

	string PriceSelector { get; }

	int MonthlyCap { get; }

	IReadOnlyList<IDataLootConfig> Loot { get; }

	int GenerationCup { get; }
}
