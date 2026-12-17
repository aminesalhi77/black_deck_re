using System.Collections.Generic;

namespace BlackDeck;

public interface IPVPFakeCardRarities
{
	int DeckPower { get; }

	IReadOnlyList<IPVPFakeCardRarity> Rarities { get; }
}
