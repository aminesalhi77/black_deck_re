namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataFuseEvent : IDataFuseEvent, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IDeckCard> <FusedCards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FuseId>k__BackingField; //Field offset: 0x18

	public override IReadOnlyList<IDeckCard> FusedCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string FuseId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataFuseEvent(List<IDeckCard> fusedCards, string fuseId) { }

	[CompilerGenerated]
	public override IReadOnlyList<IDeckCard> get_FusedCards() { }

	[CompilerGenerated]
	public override string get_FuseId() { }

}

