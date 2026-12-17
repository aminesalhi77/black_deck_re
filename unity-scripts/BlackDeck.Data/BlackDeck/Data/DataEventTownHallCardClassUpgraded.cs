namespace BlackDeck.Data;

public sealed class DataEventTownHallCardClassUpgraded : IDataEventTownHallCardClassUpgraded, IDataEventBase, IEventBase
{
	public ConfigEnums.CardClassType ClassType { get; }

	public int ClassLevel { get; }

	public DataEventTownHallCardClassUpgraded(ConfigEnums.CardClassType classType, int classLevel)
	{
	}
}
