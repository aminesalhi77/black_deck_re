namespace BlackDeck;

public interface IDataEventSoulsMixed : IDataEventBase, IEventBase
{
	ConfigEnums.ResourceType TargetSoul { get; }

	int Amount { get; }
}
