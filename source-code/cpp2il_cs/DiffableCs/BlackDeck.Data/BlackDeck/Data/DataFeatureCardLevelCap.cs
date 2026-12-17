namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(2)]
public class DataFeatureCardLevelCap : DataFeatureBase
{

	public IConfigTownHallCardLevelCap CurrentCardLevelCapConfig
	{
		 get { } //Length: 552
	}

	public DataFeatureCardLevelCap() { }

	public IConfigTownHallCardLevelCap get_CurrentCardLevelCapConfig() { }

	[NullableContext(1)]
	public int GetCurrentMaxCardLevel(IDeckCard deckCard) { }

	public int GetCurrentMaxCardLevel(int rank, RarityType rarityType) { }

}

