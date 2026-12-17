using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ActivityRewardsConfig", menuName = "ScriptableObject/ActivityRewardsConfig")]
internal class ActivityRewardsConfig : BaseConfig, IConfigActivityRewards, IAutoConfigurable
{
	[Header("Daily rewards")]
	[SerializeField]
	private List<ActivityRewardConfig> rewards;

	public IReadOnlyList<IActivityRewardConfig> Rewards => null;

	public void UpdateConfig(bool strict)
	{
	}
}
