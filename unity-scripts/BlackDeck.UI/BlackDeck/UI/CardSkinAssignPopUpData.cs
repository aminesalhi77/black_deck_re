namespace BlackDeck.UI;

public sealed class CardSkinAssignPopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public IConfigCardSkin CardSkin { get; }

	public CardSkinAssignPopUpData(IDeckCard deckCard, IConfigCardSkin cardSkin)
	{
	}
}
