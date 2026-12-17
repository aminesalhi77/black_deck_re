using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LoreViewRewardsConfig", menuName = "ScriptableObject/LoreViewRewardsConfig")]
public class ConfigLoreViewRewards : BaseConfig, IConfigLoreViewRewards, IAutoConfigurable
{
	[SerializeField]
	private List<LoreViewRewardConfig> loots;

	public ILoreViewRewardConfig GetRewardAtRank(int rank)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
