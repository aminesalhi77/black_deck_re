namespace BlackDeck;

public sealed class DataEventSummon : IDataEventSummon, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyList<ISummonItem> <SummonedItems>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IReadOnlyList<ISummonItem> SummonedItems
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventSummon(IReadOnlyList<ISummonItem> summonedItems) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IReadOnlyList<ISummonItem> get_SummonedItems() { }

}

