using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventLiveOpsLootClaim : IDataEventLiveOpsLootClaim, IDataEventBase, IEventBase
{
	public IReadOnlyList<IDataModelItem> Loot { get; }

	public string EventId { get; }

	public DataEventLiveOpsLootClaim(IReadOnlyList<IDataModelItem> loot, string eventId)
	{
	}
}
