namespace BlackDeck;

public interface IDataEventTownHallUpgraded : IDataEventBase, IEventBase
{
	ConfigEnums.FractionType FractionType { get; }
}
