namespace BlackDeck;

public interface IResourcePrice
{
	ConfigEnums.ResourceType ResourceType { get; }

	int ResourceAmount { get; }

	IResourcePrice ConvertType(ConfigEnums.ResourceType newType, float amountMultiplier = 1f);
}
