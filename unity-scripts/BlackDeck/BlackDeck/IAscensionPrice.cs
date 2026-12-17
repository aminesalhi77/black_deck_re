using System.Collections.Generic;

namespace BlackDeck;

public interface IAscensionPrice
{
	ConfigEnums.AttackTypes AttackType { get; }

	bool IsHero { get; }

	ConfigEnums.RarityType Rarity { get; }

	int Ascension { get; }

	IReadOnlyList<IResourcePrice> PriceItems { get; }
}
