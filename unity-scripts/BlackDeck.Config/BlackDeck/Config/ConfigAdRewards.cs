using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdRewardsConfig", menuName = "ScriptableObject/Ads/AdRewardsConfig", order = 103)]
public class ConfigAdRewards : BaseConfig, IConfigAdRewards, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigAdRewardsPlace> places;

	[SerializeField]
	internal List<ConfigAdRewardsBattleRewardCategory> battleRewardCategories;

	[SerializeField]
	internal List<ConfigAdRewardsBattleRewardLoot> battleRewardLoots;

	private Dictionary<string, IConfigAdRewardsPlace> _placesCache;

	private Dictionary<string, IConfigAdRewardsBattleRewardCategory> _battleRewardCategoriesCache;

	private Dictionary<string, Dictionary<string, List<IConfigAdRewardsBattleRewardLoot>>> _battleRewardLootsCache;

	private Dictionary<string, IConfigAdRewardsPlace> PlacesCache => null;

	public IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories => null;

	public IConfigAdRewardsPlace GetPlace(string placeId)
	{
		return null;
	}

	public bool HasPlace(string placeId)
	{
		return false;
	}

	public IConfigAdRewardsBattleRewardCategory GetCategory(string category)
	{
		return null;
	}

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
