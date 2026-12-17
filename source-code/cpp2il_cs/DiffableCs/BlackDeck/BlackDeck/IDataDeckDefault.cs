namespace BlackDeck;

[NullableContext(1)]
public interface IDataDeckDefault
{

	public string DeckId
	{
		 get { } //Length: 0
	}

	public string LeaderId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> StartCards
	{
		 get { } //Length: 0
	}

	public string get_DeckId() { }

	public string get_LeaderId() { }

	public IReadOnlyList<String> get_StartCards() { }

}

