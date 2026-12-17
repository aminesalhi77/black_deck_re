using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class LoreViewRewardConfig : ILoreViewRewardConfig
{
	[SerializeField]
	internal int rank;

	[SerializeField]
	internal List<DataLootConfig> loot;

	int ILoreViewRewardConfig.Rank => 0;

	IReadOnlyList<IDataLootConfig> ILoreViewRewardConfig.Loot => null;
}
