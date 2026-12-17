namespace BlackDeck.UI;

public sealed class CardSkinLevelsInfoPopUpWindowData : WindowData
{
	public IDeckCard DeckCard { get; }

	public IConfigCardSkin CardSkin { get; }

	public bool IsInfoState { get; }

	public CardSkinLevelsInfoPopUpWindowData(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState)
	{
	}
}
