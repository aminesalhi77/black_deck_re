namespace BlackDeck;

public interface IDataEventTownHallCardClassUpgraded : IDataEventBase, IEventBase
{
	ConfigEnums.CardClassType ClassType { get; }

	int ClassLevel { get; }
}
