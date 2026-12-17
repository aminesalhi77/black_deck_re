namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardLevelUp : IDataEventCardLevelUp, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDataModelCard <OldCard>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<ICardBase> <Sacrifices>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<IDeckCard> <SacrificesCards>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x30

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDataModelCard OldCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override List<ICardBase> Sacrifices
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override List<IDeckCard> SacrificesCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardLevelUp(string cardId, IDataModelCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards, string source) { }

	public DataEventCardLevelUp(string cardId, string source) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IDataModelCard get_OldCard() { }

	[CompilerGenerated]
	public override List<ICardBase> get_Sacrifices() { }

	[CompilerGenerated]
	public override List<IDeckCard> get_SacrificesCards() { }

	[CompilerGenerated]
	public override string get_Source() { }

}

