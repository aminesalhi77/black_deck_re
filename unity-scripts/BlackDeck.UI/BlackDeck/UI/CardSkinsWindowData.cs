using System.Collections.Generic;

namespace BlackDeck.UI;

public sealed class CardSkinsWindowData : WindowData
{
	public IDeckCard DeckCard { get; }

	public IReadOnlyList<IConfigCardSkin> CardSkinConfigs { get; }

	public CardSkinsWindowData(IDeckCard deckCard, IReadOnlyList<IConfigCardSkin> cardSkinConfigs)
	{
	}
}
