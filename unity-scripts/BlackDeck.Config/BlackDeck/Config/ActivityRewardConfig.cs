using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ActivityRewardConfig : IActivityRewardConfig
{
	[SerializeField]
	private int minutes;

	[SerializeField]
	private DataLootConfig loot;

	int IActivityRewardConfig.Minutes => 0;

	IDataLootConfig IActivityRewardConfig.Reward => null;

	public ActivityRewardConfig(int minutes, DataLootConfig loot)
	{
	}
}
