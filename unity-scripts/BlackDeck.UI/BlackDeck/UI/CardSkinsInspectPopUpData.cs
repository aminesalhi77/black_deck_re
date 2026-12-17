namespace BlackDeck.UI;

public sealed class CardSkinsInspectPopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public ConfigEnums.CardSkinsInspectMode CardSkinsInspectMode { get; }

	public CardSkinsInspectPopUpData(IDeckCard deckCard, ConfigEnums.CardSkinsInspectMode cardSkinsInspectMode)
	{
	}
}
