namespace BlackDeck.Data;

public class DataEventNotificationsReceiveBattlePassExp : IDataEventNotificationsReceiveBattlePassExp, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public int EventScore { get; }

	public SourceData Source { get; }

	public DataEventNotificationsReceiveBattlePassExp(string eventId, int eventScore, SourceData source)
	{
	}
}
