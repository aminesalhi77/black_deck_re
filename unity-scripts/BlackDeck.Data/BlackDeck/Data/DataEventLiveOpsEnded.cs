namespace BlackDeck.Data;

public class DataEventLiveOpsEnded : IDataEventLiveOpsEnded, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public DataEventLiveOpsEnded(string eventId)
	{
	}
}
