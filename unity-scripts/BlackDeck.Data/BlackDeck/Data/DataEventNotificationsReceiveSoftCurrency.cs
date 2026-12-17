namespace BlackDeck.Data;

public class DataEventNotificationsReceiveSoftCurrency : IDataEventNotificationsReceiveSoftCurrency, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public int EventScore { get; }

	public DataEventNotificationsReceiveSoftCurrency(string eventId, int eventScore)
	{
	}
}
