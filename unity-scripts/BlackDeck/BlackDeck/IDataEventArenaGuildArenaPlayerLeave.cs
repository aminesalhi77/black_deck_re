namespace BlackDeck;

public interface IDataEventArenaGuildArenaPlayerLeave : IDataEventBase, IEventBase
{
	string PlayerId { get; }
}
