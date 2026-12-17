namespace BlackDeck;

[NullableContext(1)]
public interface ICardComparisonResult
{

	public IReadOnlyList<ICardDifference> Differences
	{
		 get { } //Length: 0
	}

	public IDeckCard FirstCard
	{
		 get { } //Length: 0
	}

	public IDeckCard SecondCard
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ICardDifference> get_Differences() { }

	public IDeckCard get_FirstCard() { }

	public IDeckCard get_SecondCard() { }

	public ICardDifference GetDifference(CardPropertyType property) { }

	public bool HasDifference(CardPropertyType property) { }

}

