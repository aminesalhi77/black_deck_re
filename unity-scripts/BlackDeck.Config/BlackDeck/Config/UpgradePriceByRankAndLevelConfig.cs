using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class UpgradePriceByRankAndLevelConfig
{
	[SerializeField]
	[FromCsv("Rank")]
	private int rank;

	[SerializeField]
	private List<UpgradePriceByLevelConfig> prices;

	public int Rank => 0;

	public List<UpgradePriceByLevelConfig> Prices => null;

	public void Add(UpgradePriceByLevelConfig upgradePriceByLevelConfig)
	{
	}
}
