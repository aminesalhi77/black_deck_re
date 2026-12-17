namespace BlackDeck;

public interface IConfigMarketSlot
{
	ConfigEnums.ResourceType ResourceType { get; }

	int Price { get; }
}
