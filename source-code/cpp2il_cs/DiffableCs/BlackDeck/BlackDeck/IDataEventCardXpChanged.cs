namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardXpChanged : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<IDeckCard, Int32> CardSpendDict
	{
		 get { } //Length: 0
	}

	public DataEventCardXpPlace DataEventPlace
	{
		 get { } //Length: 0
	}

	public int GainedCardExp
	{
		 get { } //Length: 0
	}

	public bool IsBattleWin
	{
		 get { } //Length: 0
	}

	public bool IsSparringPitLevelUp
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"count", "exp"})]
	public IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> ResourceSpendDict
	{
		 get { } //Length: 0
	}

	public string Source
	{
		 get { } //Length: 0
	}

	public int SparringPitSlotIndex
	{
		 get { } //Length: 0
	}

	public int SparringPitSlotLevel
	{
		 get { } //Length: 0
	}

	public int SparringPitTimeLevelUp
	{
		 get { } //Length: 0
	}

	public int TimeFromPrevious
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IReadOnlyDictionary<IDeckCard, Int32> get_CardSpendDict() { }

	public DataEventCardXpPlace get_DataEventPlace() { }

	public int get_GainedCardExp() { }

	public bool get_IsBattleWin() { }

	public bool get_IsSparringPitLevelUp() { }

	public IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> get_ResourceSpendDict() { }

	public string get_Source() { }

	public int get_SparringPitSlotIndex() { }

	public int get_SparringPitSlotLevel() { }

	public int get_SparringPitTimeLevelUp() { }

	public int get_TimeFromPrevious() { }

}

