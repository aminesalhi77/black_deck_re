namespace BlackDeck;

public interface IDataEventLuckyBoardTriggered : IDataEventBase, IEventBase
{
	string PackId { get; }
}
