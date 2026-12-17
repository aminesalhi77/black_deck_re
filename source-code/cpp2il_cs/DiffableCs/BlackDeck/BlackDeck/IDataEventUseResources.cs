namespace BlackDeck;

public interface IDataEventUseResources : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IReadOnlyCollection<IDataModelItem> Items
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IReadOnlyCollection<IDataModelItem> get_Items() { }

}

