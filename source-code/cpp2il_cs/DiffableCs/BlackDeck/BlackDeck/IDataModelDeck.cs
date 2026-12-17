namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelDeck
{

	public IReadOnlyList<String> CardsIds
	{
		 get { } //Length: 0
	}

	public string DeckID
	{
		 get { } //Length: 0
	}

	public string GetLeaderID
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_CardsIds() { }

	public string get_DeckID() { }

	public string get_GetLeaderID() { }

}

