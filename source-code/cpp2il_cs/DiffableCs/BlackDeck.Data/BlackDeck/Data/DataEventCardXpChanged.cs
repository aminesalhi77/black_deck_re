namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventCardXpChanged : IDataEventCardXpChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly DataEventCardXpPlace <DataEventPlace>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <GainedCardExp>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsBattleWin>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"count", "exp"})]
	private readonly IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> <ResourceSpendDict>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<IDeckCard, Int32> <CardSpendDict>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly int <SparringPitSlotIndex>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <SparringPitSlotLevel>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly bool <IsSparringPitLevelUp>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <SparringPitTimeLevelUp>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <TimeFromPrevious>k__BackingField; //Field offset: 0x58

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyDictionary<IDeckCard, Int32> CardSpendDict
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override DataEventCardXpPlace DataEventPlace
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int GainedCardExp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsBattleWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsSparringPitLevelUp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"count", "exp"})]
	public override IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> ResourceSpendDict
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int SparringPitSlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int SparringPitSlotLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int SparringPitTimeLevelUp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int TimeFromPrevious
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardXpChanged(string cardId, int gainedCardExp, int sparringPitSlotIndex, int sparringPitSlotLevel, int timeToLevelUp, bool isLevelUp, int timeFromPrevious) { }

	public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<ResourceType, ValueTuple`2<Int32, Int32>> resourceSpendDict) { }

	public DataEventCardXpChanged(string cardId, string source, int gainedCardExp, bool isBattleWin) { }

	public DataEventCardXpChanged(string cardId, int gainedCardExp, DataEventCardXpPlace place) { }

	public DataEventCardXpChanged(string cardId, int gainedCardExp, Dictionary<IDeckCard, Int32> cardSpendDict) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<IDeckCard, Int32> get_CardSpendDict() { }

	[CompilerGenerated]
	public override DataEventCardXpPlace get_DataEventPlace() { }

	[CompilerGenerated]
	public override int get_GainedCardExp() { }

	[CompilerGenerated]
	public override bool get_IsBattleWin() { }

	[CompilerGenerated]
	public override bool get_IsSparringPitLevelUp() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<ResourceType, ValueTuple`2<Int32, Int32>> get_ResourceSpendDict() { }

	[CompilerGenerated]
	public override string get_Source() { }

	[CompilerGenerated]
	public override int get_SparringPitSlotIndex() { }

	[CompilerGenerated]
	public override int get_SparringPitSlotLevel() { }

	[CompilerGenerated]
	public override int get_SparringPitTimeLevelUp() { }

	[CompilerGenerated]
	public override int get_TimeFromPrevious() { }

}

