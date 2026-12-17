namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureResources : DataFeatureBase
{
	private DataFeatureGuilds _featureGuilds; //Field offset: 0x20

	public DataFeatureResources() { }

	public int GetResourceMaxValue(int rank, ResourceType resourceType) { }

	public int GetResourceRegenTime(ResourceType resourceType) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

