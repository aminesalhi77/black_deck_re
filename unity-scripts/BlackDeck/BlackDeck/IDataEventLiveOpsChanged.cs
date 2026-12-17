namespace BlackDeck;

public interface IDataEventLiveOpsChanged : IDataEventBase, IEventBase
{
	string EventId { get; }
}
