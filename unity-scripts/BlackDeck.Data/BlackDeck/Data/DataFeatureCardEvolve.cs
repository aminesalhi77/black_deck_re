namespace BlackDeck.Data;

public class DataFeatureCardEvolve : DataFeatureBase
{
	public bool IsCardReadyToEvolve(IDeckCard card)
	{
		return false;
	}

	public IEvolveCard GetEvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount)
	{
		return null;
	}

	public ConfigEnums.ResourceType GetEvolvePriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public int GetSacrificeCountForEvolve(IDeckCard card)
	{
		return 0;
	}

	public bool CheckEvolvePrice(IDeckCard card)
	{
		return false;
	}

	public int GetEvolvePrice(IDeckCard card)
	{
		return 0;
	}
}
