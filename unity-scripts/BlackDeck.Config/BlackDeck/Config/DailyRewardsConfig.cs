using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DailyRewardsConfig", menuName = "ScriptableObject/DailyRewardsConfig")]
internal class DailyRewardsConfig : BaseConfig, IConfigDailyRewards, IAutoConfigurable
{
	[SerializeField]
	private int lineDays;

	[SerializeField]
	private int blockDays;

	[SerializeField]
	private List<DataLoot> rewards;

	public int LineDays => 0;

	public int BlockDays => 0;

	public IReadOnlyList<IDataLoot> Rewards => null;

	public void UpdateConfig(bool strict)
	{
	}
}
