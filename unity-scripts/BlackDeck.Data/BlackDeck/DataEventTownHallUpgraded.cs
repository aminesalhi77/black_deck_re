namespace BlackDeck;

public class DataEventTownHallUpgraded : IDataEventTownHallUpgraded, IDataEventBase, IEventBase
{
	public ConfigEnums.FractionType FractionType { get; }

	public DataEventTownHallUpgraded(ConfigEnums.FractionType fractionType)
	{
	}
}
