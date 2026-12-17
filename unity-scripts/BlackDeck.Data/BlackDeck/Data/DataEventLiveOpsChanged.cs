namespace BlackDeck.Data;

public class DataEventLiveOpsChanged : IDataEventLiveOpsChanged, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public DataEventLiveOpsChanged(string eventId)
	{
	}
}
