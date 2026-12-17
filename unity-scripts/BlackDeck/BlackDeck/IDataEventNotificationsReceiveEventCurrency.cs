using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventNotificationsReceiveEventCurrency : IDataEventBase, IEventBase
{
	string EventId { get; }

	IReadOnlyList<IDataModelItem> Items { get; }
}
