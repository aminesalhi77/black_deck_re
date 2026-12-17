namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardEvolve : IDataEventCardEvolve, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IDeckCard <Card>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDeckCard <OldCard>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<ICardBase> <Sacrifices>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<IDeckCard> <SacrificesCards>k__BackingField; //Field offset: 0x28

	public override IDeckCard Card
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDeckCard OldCard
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

	public DataEventCardEvolve(IDeckCard card, IDeckCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards) { }

	[CompilerGenerated]
	public override IDeckCard get_Card() { }

	[CompilerGenerated]
	public override IDeckCard get_OldCard() { }

	[CompilerGenerated]
	public override List<ICardBase> get_Sacrifices() { }

	[CompilerGenerated]
	public override List<IDeckCard> get_SacrificesCards() { }

}

