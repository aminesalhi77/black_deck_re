using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelAdRewards
{
	IReadOnlyDictionary<string, int> RewardCategories { get; }

	IReadOnlyDictionary<string, IDataModelAdRewardsPlaceCategory> Places { get; }

	int Counter { get; }

	int TowerCounter { get; }
}
