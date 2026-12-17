using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventLiveOpsLootClaim : IDataEventBase, IEventBase
{
	IReadOnlyList<IDataModelItem> Loot { get; }

	string EventId { get; }
}
