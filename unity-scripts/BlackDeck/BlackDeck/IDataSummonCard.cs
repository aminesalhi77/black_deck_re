using System.Collections.Generic;

namespace BlackDeck;

public interface IDataSummonCard
{
	ConfigEnums.SummonRarityType Rarity { get; }

	IReadOnlyList<IConfigCard> Cards { get; }
}
