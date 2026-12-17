namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGods
{

	public IReadOnlyList<IDataModelCard> Cards
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Boolean> NewFoundedCards
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> Shards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> get_Cards() { }

	public IReadOnlyDictionary<String, Boolean> get_NewFoundedCards() { }

	public IReadOnlyDictionary<String, Int32> get_Shards() { }

	public float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public bool HasShard(string cardId, int amount) { }

	public bool IsAnyNewCardByType(CardTypes cardType) { }

	public bool IsNewCard(string cardId) { }

	public int NewCardsCount() { }

}

