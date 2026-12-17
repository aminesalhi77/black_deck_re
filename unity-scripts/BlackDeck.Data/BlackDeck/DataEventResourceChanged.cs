namespace BlackDeck;

public sealed class DataEventResourceChanged : IDataEventResourceChanged, IDataEventBase, IEventBase
{
	public ConfigEnums.ResourceType ResourceType { get; }

	public int Amount { get; }

	public DataEventResourceChanged(ConfigEnums.ResourceType resourceType, int amount)
	{
	}
}
