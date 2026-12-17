namespace BlackDeck.Data;

public class DataEventNotificationsReceiveEventScore : IDataEventNotificationsReceiveEventScore, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public int EventScore { get; }

	public SourceData Source { get; }

	public DataEventNotificationsReceiveEventScore(string eventId, int eventScore, SourceData source)
	{
	}
}
