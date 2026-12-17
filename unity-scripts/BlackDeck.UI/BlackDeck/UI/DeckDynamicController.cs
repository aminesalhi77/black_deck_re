using System.Collections.Generic;

namespace BlackDeck.UI;

public class DeckDynamicController
{
	public string SId;

	public IReadOnlyList<IDeckCard> Cards;

	public ConfigEnums.DeckType DeckType;
}
