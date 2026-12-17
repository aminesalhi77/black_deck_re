namespace BlackDeck.Data;

public class DataFeatureSummon : DataFeatureBase
{
	private DataFeatureLiveOps _featureLiveOps;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType)
	{
		return ConfigEnums.RarityType.None;
	}

	public string GetSummonChipCurrency(string summonType)
	{
		return null;
	}

	public int GetChipPrice(string summonType)
	{
		return 0;
	}

	public int GetSummonPrice(string summonType)
	{
		return 0;
	}

	public int GetSummonPrice10(string summonType)
	{
		return 0;
	}

	public int GetSummonPriceCustom(string summonType, int summonCount)
	{
		return 0;
	}

	public IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity)
	{
		return null;
	}

	public IDataSummonPanelConfig GetSummonPanelConfig(string summonType)
	{
		return null;
	}

	public IDataSummonPanel GetSummonPanel(string summonType)
	{
		return null;
	}
}
