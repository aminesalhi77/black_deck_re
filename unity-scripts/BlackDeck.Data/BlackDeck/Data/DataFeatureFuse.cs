using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureFuse : DataFeatureBase
{
	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
	{
		return null;
	}

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
	{
		return null;
	}

	private IReadOnlyList<IConfigFuseCard> GetFusesWithLimit(IEnumerable<IConfigFuseCard> fuses)
	{
		return null;
	}

	public bool IsLimitedTimeEvent(string mainFuseId)
	{
		return false;
	}

	public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig)
	{
		return false;
	}
}
