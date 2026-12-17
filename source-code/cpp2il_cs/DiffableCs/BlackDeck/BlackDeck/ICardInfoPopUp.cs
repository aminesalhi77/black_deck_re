namespace BlackDeck;

[NullableContext(1)]
public interface ICardInfoPopUp
{

	public IDeckCard DeckCard
	{
		 get { } //Length: 0
	}

	public CardInfoViewMode ViewMode
	{
		 get { } //Length: 0
	}

	public IDeckCard get_DeckCard() { }

	public CardInfoViewMode get_ViewMode() { }

}

