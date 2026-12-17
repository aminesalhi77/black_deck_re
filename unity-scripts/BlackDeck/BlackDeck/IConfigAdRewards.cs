using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAdRewards
{
	IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories { get; }

	IConfigAdRewardsPlace GetPlace(string placeId);

	IConfigAdRewardsBattleRewardCategory GetCategory(string category);

	IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category);

	bool HasPlace(string placeId);
}
