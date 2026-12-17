namespace BlackDeck;

public class DataEventUseResources : IDataEventUseResources, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyCollection<IDataModelItem> <Items>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IReadOnlyCollection<IDataModelItem> Items
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventUseResources(IReadOnlyCollection<IDataModelItem> items) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IReadOnlyCollection<IDataModelItem> get_Items() { }

}

