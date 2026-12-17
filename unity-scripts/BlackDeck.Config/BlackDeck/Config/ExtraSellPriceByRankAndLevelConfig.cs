using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ExtraSellPriceByRankAndLevelConfig
{
	[FromCsv("Rank")]
	[SerializeField]
	private int rank;

	[SerializeField]
	private List<ExtraSellPriceByLevelConfig> prices;

	public int Rank => 0;

	public List<ExtraSellPriceByLevelConfig> Prices => null;

	public void Add(ExtraSellPriceByLevelConfig upgradePriceByLevelConfig)
	{
	}
}
