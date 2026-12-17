namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelArenaPlayer
{

	public string Avatar
	{
		 get { } //Length: 0
	}

	public bool Bot
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<CardClassType, Int32> CardClasses
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> Cards0
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> Cards1
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> Cards2
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> CardsAttackData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> CardsDefendData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> CardsGods0
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> CardsGods1
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCard> CardsGods2
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		 get { } //Length: 0
	}

	public int Cups
	{
		 get { } //Length: 0
	}

	public int DeckPowerDefend
	{
		 get { } //Length: 0
	}

	public PlayerDifficulty Difficulty
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<FractionType, Int32> Faction
	{
		 get { } //Length: 0
	}

	public int HistoricalDeckPower
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsDefendTime
	{
		 get { } //Length: 0
	}

	public bool IsSubscription
	{
		 get { } //Length: 0
	}

	public long LastSyncTime
	{
		 get { } //Length: 0
	}

	public Leagues League
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int Position
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public long TimeServer
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> Traits
	{
		 get { } //Length: 0
	}

	public bool Equals(IDataModelArenaPlayer other) { }

	public string get_Avatar() { }

	public bool get_Bot() { }

	public IReadOnlyDictionary<CardClassType, Int32> get_CardClasses() { }

	public IReadOnlyList<IDataModelCard> get_Cards0() { }

	public IReadOnlyList<IDataModelCard> get_Cards1() { }

	public IReadOnlyList<IDataModelCard> get_Cards2() { }

	public IReadOnlyList<IDataModelCard> get_CardsAttackData() { }

	public IReadOnlyList<IDataModelCard> get_CardsDefendData() { }

	public IReadOnlyList<IDataModelCard> get_CardsGods0() { }

	public IReadOnlyList<IDataModelCard> get_CardsGods1() { }

	public IReadOnlyList<IDataModelCard> get_CardsGods2() { }

	public IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	public int get_Cups() { }

	public int get_DeckPowerDefend() { }

	public PlayerDifficulty get_Difficulty() { }

	public IReadOnlyDictionary<FractionType, Int32> get_Faction() { }

	public int get_HistoricalDeckPower() { }

	public string get_Id() { }

	public bool get_IsDefendTime() { }

	public bool get_IsSubscription() { }

	public long get_LastSyncTime() { }

	public Leagues get_League() { }

	public string get_Name() { }

	public int get_Position() { }

	public int get_Rank() { }

	public long get_TimeServer() { }

	public IReadOnlyDictionary<String, Int32> get_Traits() { }

	public float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public int GetTraitLevel(IConfigCard card, string cardId) { }

	public void LoadDecks(IReadOnlyList<String> deckIds, IReadOnlyList<NetworkPlayerDeck> decks) { }

}

