namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGodsDecks
{

	public IReadOnlyDictionary<String, IDataModelDeck> Decks
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelDeck> get_Decks() { }

	public IDataModelDeck GetDeck(string deckName) { }

	public bool HasDeck(string deckName) { }

}

