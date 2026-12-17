using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureRank : IFeature
{
	bool IsLock(ConfigEnums.LockFeature feature, bool isVisible, out IRankLock lockConfig);

	IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage);
}
