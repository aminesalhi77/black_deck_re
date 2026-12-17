namespace BlackDeck;

public interface IConfigCardSkinUpgradeLevel
{
	int Level { get; }

	int Price { get; }

	ConfigEnums.ResourceType ResourceType { get; }
}
