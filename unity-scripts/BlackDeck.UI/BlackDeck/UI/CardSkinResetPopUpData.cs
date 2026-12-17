namespace BlackDeck.UI;

public sealed class CardSkinResetPopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public IConfigCardSkin CardSkin { get; }

	public CardSkinResetPopUpData(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}
}
