namespace BlackDeck;

public class DataEventBattlePassXpReceived : IDataEventBattlePassXpReceived, IDataEventBase, IEventBase
{
	public string EventId { get; }

	public DataEventBattlePassXpReceived(string eventId)
	{
	}
}
