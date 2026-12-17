namespace BlackDeck;

public interface IDataEventGodsCardUpgraded : IDataEventBase, IEventBase
{
	string CardId { get; }

	GodsCardUpdateType GodsCardUpdateType { get; }
}
