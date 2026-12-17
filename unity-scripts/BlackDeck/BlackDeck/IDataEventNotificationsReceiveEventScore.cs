namespace BlackDeck;

public interface IDataEventNotificationsReceiveEventScore : IDataEventBase, IEventBase
{
	string EventId { get; }

	int EventScore { get; }

	SourceData Source { get; }
}
