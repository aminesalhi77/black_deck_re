namespace BlackDeck.Data;

public class DataEventArenaGuildArenaPlayerLeave : IDataEventArenaGuildArenaPlayerLeave, IDataEventBase, IEventBase
{
	public string PlayerId { get; }

	public DataEventArenaGuildArenaPlayerLeave(string playerId)
	{
	}
}
