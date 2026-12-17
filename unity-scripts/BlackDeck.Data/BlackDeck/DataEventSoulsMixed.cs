namespace BlackDeck;

public sealed class DataEventSoulsMixed : IDataEventSoulsMixed, IDataEventBase, IEventBase
{
	public ConfigEnums.ResourceType TargetSoul { get; }

	public int Amount { get; }

	public DataEventSoulsMixed(ConfigEnums.ResourceType targetSoul, int amount)
	{
	}
}
