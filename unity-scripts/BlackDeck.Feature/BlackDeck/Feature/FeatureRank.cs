using System.Collections.Generic;
using BlackDeck.Data;
using BlackDeck.Features;

namespace BlackDeck.Feature;

public class FeatureRank : FeatureBase, IFeatureRank, IFeature
{
	private DataFeatureRank _dataFeatureRank;

	public override void OnInitialized()
	{
	}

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
