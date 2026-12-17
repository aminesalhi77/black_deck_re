namespace BlackDeck;

public interface IDataEventResourceChanged : IDataEventBase, IEventBase
{
	ConfigEnums.ResourceType ResourceType { get; }

	int Amount { get; }
}
