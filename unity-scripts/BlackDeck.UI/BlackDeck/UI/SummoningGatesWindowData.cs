using System.Collections.Generic;

namespace BlackDeck.UI;

public class SummoningGatesWindowData : WindowData
{
	public IReadOnlyList<ISummonItem> SummonedItems { get; }

	public IReadOnlyList<ISummonItem> SummonedItemsVisible { get; }

	public SummoningGatesWindowData(IReadOnlyList<ISummonItem> summonedItems, IReadOnlyList<ISummonItem> summonedItemsVisible)
	{
	}

	public SummoningGatesWindowData(ISummonItem summonedItem)
	{
	}
}
