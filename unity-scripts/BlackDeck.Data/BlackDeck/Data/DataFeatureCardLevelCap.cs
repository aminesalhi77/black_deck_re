namespace BlackDeck.Data;

public class DataFeatureCardLevelCap : DataFeatureBase
{
	public IConfigTownHallCardLevelCap? CurrentCardLevelCapConfig => null;

	public int GetCurrentMaxCardLevel(IDeckCard deckCard)
	{
		return 0;
	}

	public int GetCurrentMaxCardLevel(int rank, ConfigEnums.RarityType rarityType)
	{
		return 0;
	}
}
