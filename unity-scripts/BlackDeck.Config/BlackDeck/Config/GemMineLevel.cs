using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class GemMineLevel : IGemMineLevel
{
	[FromCsv("UpgradePrice")]
	[SerializeField]
	internal int upgradePrice;

	[SerializeField]
	[FromCsv("ResourcePerDay")]
	internal int resourcePerDay;

	[SerializeField]
	[FromCsv("ResourceCap")]
	internal int resourceCap;

	int IGemMineLevel.UpgradePrice => 0;

	int IGemMineLevel.ResourceCap => 0;

	public double GetRegenTime()
	{
		return 0.0;
	}
}
