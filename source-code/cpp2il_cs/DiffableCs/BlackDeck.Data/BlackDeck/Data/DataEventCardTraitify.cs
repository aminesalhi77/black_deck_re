namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardTraitify : IDataEventCardTraitify, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ICardBase> <Sacrifices>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<IDeckCard> <SacrificesCards>k__BackingField; //Field offset: 0x20

	public override string CardId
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

	public DataEventCardTraitify(string oldCardId, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override List<ICardBase> get_Sacrifices() { }

	[CompilerGenerated]
	public override List<IDeckCard> get_SacrificesCards() { }

}

