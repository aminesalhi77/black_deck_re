using System.Collections.Generic;

namespace BlackDeck;

public class DataEventUseResources : IDataEventUseResources, IDataEventBase, IEventBase
{
	public IReadOnlyCollection<IDataModelItem> Items { get; }

	public DataEventUseResources(IReadOnlyCollection<IDataModelItem> items)
	{
	}
}
