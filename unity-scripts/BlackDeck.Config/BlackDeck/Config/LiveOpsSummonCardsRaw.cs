using System;
using System.Collections.Generic;

namespace BlackDeck.Config;

[Serializable]
internal class LiveOpsSummonCardsRaw
{
	public ConfigEnums.SummonRarityType rarity;

	public List<string> cards;
}
