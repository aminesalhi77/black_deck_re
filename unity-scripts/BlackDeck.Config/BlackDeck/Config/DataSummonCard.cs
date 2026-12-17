using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSummonCard : IDataSummonCard
{
	[SerializeField]
	private ConfigEnums.SummonRarityType rarity;

	[SerializeField]
	private List<CardConfig> cards;

	public ConfigEnums.SummonRarityType Rarity => ConfigEnums.SummonRarityType.UnitCommon;

	public IReadOnlyList<IConfigCard> Cards => null;

	public DataSummonCard(ConfigEnums.SummonRarityType rarity, List<CardConfig> cards)
	{
	}
}
