namespace BlackDeck.Data;

public sealed class DataEventGodsCardUpgraded : IDataEventGodsCardUpgraded, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public GodsCardUpdateType GodsCardUpdateType { get; }

	public DataEventGodsCardUpgraded(GodsCardUpdateType godsCardUpdateType, string cardId)
	{
	}
}
