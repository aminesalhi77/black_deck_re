namespace BlackDeck.UI;

public sealed class CardSkinInfoPopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public IConfigCardSkin CardSkin { get; }

	public bool IsInfoState { get; }

	public CardSkinInfoPopUpData(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState)
	{
	}
}
