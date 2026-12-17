namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeaturePossibleLoot : DataFeatureBase
{
	public Dictionary<String, List`1<IDataModelItem>> CachedLoot; //Field offset: 0x20

	public DataFeaturePossibleLoot() { }

	public void ClearCache(string lootPackageId) { }

}

