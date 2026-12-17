using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeaturePossibleLoot : DataFeatureBase
{
	public Dictionary<string, List<IDataModelItem>> CachedLoot;

	public void ClearCache(string lootPackageId)
	{
	}
}
