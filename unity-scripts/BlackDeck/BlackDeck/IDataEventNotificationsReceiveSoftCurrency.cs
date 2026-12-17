namespace BlackDeck;

public interface IDataEventNotificationsReceiveSoftCurrency : IDataEventBase, IEventBase
{
	string EventId { get; }

	int EventScore { get; }
}
