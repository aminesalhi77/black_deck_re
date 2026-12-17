namespace BlackDeck.Data;

public class DataFeatureResources : DataFeatureBase
{
	private DataFeatureGuilds _featureGuilds;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}

	public int GetResourceRegenTime(ConfigEnums.ResourceType resourceType)
	{
		return 0;
	}
}
