namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelDecks
{

	public IReadOnlyDictionary<String, IDataModelDeck> Decks
	{
		 get { } //Length: 0
	}

	public string DefendDeck
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelDeck> FrozenDecks
	{
		 get { } //Length: 0
	}

	public string SelectedDeck
	{
		 get { } //Length: 0
	}

	public string SelectedGuildBossDeck
	{
		 get { } //Length: 0
	}

	public string SelectedGuildWarAttackDeck
	{
		 get { } //Length: 0
	}

	public string SelectedGuildWarDefendDeck
	{
		 get { } //Length: 0
	}

	public string SelectedGuildWarGodsAttackDeck
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelDeck> get_Decks() { }

	public string get_DefendDeck() { }

	public IReadOnlyDictionary<String, IDataModelDeck> get_FrozenDecks() { }

	public string get_SelectedDeck() { }

	public string get_SelectedGuildBossDeck() { }

	public string get_SelectedGuildWarAttackDeck() { }

	public string get_SelectedGuildWarDefendDeck() { }

	public string get_SelectedGuildWarGodsAttackDeck() { }

	public IDataModelDeck GetDeck(string deckName) { }

	public IDataModelDeck GetFrozenDeck(string deckName) { }

	public string GetSelectedDeck(DeckType deckType) { }

	public int GetSelectedDeckIndex(DeckType deckType) { }

	public bool HasDeck(string deckName) { }

}

