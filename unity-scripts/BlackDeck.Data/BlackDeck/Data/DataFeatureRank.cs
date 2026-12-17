using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureRank : DataFeatureBase
{
	public IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage)
	{
		return null;
	}

	public bool IsLock(ConfigEnums.LockFeature feature, bool isVisible, out IRankLock lockConfig)
	{
		lockConfig = null;
		return false;
	}
}
