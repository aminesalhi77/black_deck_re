using System.Collections.Generic;

namespace BlackDeck.UI;

public class GodsSummoningResultWindowData : WindowData
{
	public IReadOnlyList<ISummonItem> SummonedItems { get; }

	public GodsSummoningResultWindowData(IReadOnlyList<ISummonItem> summonedItems)
	{
	}
}
