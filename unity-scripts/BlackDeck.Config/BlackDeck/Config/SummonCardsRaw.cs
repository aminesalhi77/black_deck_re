using System;
using System.Collections.Generic;

namespace BlackDeck.Config;

[Serializable]
internal class SummonCardsRaw
{
	public ConfigEnums.RarityType rarity;

	public List<string> cards;
}
