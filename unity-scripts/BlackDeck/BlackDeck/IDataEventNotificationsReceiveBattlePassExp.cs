namespace BlackDeck;

public interface IDataEventNotificationsReceiveBattlePassExp : IDataEventBase, IEventBase
{
	string EventId { get; }

	int EventScore { get; }

	SourceData Source { get; }
}
