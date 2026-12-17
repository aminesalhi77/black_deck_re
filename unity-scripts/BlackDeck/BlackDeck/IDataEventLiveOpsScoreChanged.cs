namespace BlackDeck;

public interface IDataEventLiveOpsScoreChanged : IDataEventBase, IEventBase
{
	string EventId { get; }
}
