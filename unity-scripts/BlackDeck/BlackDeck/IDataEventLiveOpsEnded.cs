namespace BlackDeck;

public interface IDataEventLiveOpsEnded : IDataEventBase, IEventBase
{
	string EventId { get; }
}
