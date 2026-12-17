using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class LeaguePossibleLootPopUpData : WindowData
{
	public Dictionary<string, ILootPackage> SpecialLoot;

	public ILootPackage LootPackage;

	public int Count;

	public string Description;
}
