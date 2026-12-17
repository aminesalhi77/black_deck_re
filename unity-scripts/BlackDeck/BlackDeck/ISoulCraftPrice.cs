namespace BlackDeck;

public interface ISoulCraftPrice
{
	ConfigEnums.ResourceType TargetResourceType { get; }

	int Price { get; }
}
