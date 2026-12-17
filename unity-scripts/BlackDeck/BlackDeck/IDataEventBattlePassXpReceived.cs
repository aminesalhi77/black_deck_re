namespace BlackDeck;

public interface IDataEventBattlePassXpReceived : IDataEventBase, IEventBase
{
	string EventId { get; }
}
