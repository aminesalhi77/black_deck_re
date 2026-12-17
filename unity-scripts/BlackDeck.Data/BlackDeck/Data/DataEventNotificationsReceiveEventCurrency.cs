using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventNotificationsReceiveEventCurrency : IDataEventNotificationsReceiveEventCurrency, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public IReadOnlyList<IDataModelItem> Items { get; }

	public DataEventNotificationsReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> items)
	{
	}
}
