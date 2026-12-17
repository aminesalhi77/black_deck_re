using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;

namespace BlackDeck;

public interface IConfigConverter
{
	string ShardFoodCategory { get; }

	IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts { get; }

	IReadOnlyList<ObscuredInt> RarityToSunShardsPrices { get; }

	IReadOnlyList<IConfigConverterItem> Items { get; }
}
