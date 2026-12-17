using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventUseResources : IDataEventBase, IEventBase
{
	IReadOnlyCollection<IDataModelItem> Items { get; }
}
