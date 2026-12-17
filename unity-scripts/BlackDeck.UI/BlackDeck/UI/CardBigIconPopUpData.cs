namespace BlackDeck.UI;

public class CardBigIconPopUpData : WindowData
{
	public IDeckCard DeckCard { get; }

	public bool IsShowRewardState { get; }

	public bool IsDefaultCardSprite { get; }

	public IConfigCardSkin ConfigCardSkin { get; }

	public bool IsCardState { get; }

	public CardBigIconPopUpData(IDeckCard deckCard, bool isShowRewardState, bool isDefaultCardSprite)
	{
	}

	public CardBigIconPopUpData(IConfigCardSkin configCardSkin)
	{
	}
}
