namespace BlackDeck.UI;

public class CardUpgradeWindowData : WindowData
{
	public ICardBase CardBase { get; }

	public IDeckCard? DeckCard => null;

	public IExpCard? ExpCard => null;

	public CardUpgradeWindowData(ICardBase cardBase)
	{
	}
}
