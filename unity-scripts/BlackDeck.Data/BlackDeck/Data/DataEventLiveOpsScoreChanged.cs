namespace BlackDeck.Data;

public class DataEventLiveOpsScoreChanged : IDataEventLiveOpsScoreChanged, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public DataEventLiveOpsScoreChanged(string eventId)
	{
	}
}
