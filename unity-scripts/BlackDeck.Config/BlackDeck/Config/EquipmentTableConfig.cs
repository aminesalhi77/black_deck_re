using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "EquipmentTableConfig", menuName = "ScriptableObject/Equipment/EquipmentTableConfig", order = 101)]
public class EquipmentTableConfig : BaseConfig, IConfigEquipmentTable, IAutoConfigurable
{
	[SerializeField]
	private List<UpgradePriceByRankAndLevelConfig> upgradePriceByRankAndLevels;

	[SerializeField]
	private List<RarityMultiplierConfig> rarityMultipliers;

	[SerializeField]
	private List<SetMultiplierConfig> setMultipliers;

	[SerializeField]
	private List<RankMultiplierConfig> rankMultipliers;

	[SerializeField]
	private List<SlotMultiplierConfig> slotMultipliers;

	[SerializeField]
	private BasePriceConfig basePrices;

	[SerializeField]
	private List<CounterWeightsConfig> counterWeights;

	[SerializeField]
	private List<ExtraSellPriceByRankAndLevelConfig> extraSellPriceByRankAndLevels;

	private Dictionary<EquipmentRarity, int[]> _attributeLevelBuyRarity;

	public int GetAttributeLevelByRarity(EquipmentRarity rarity, int number)
	{
		return 0;
	}

	public int GetSellPrice(IDataModelEquipment equipment)
	{
		return 0;
	}

	public int GetBuyPrice(IDataModelEquipment equipment)
	{
		return 0;
	}

	private (float, float, float, float) GetEquipmentMultiplier(IDataModelEquipment equipment)
	{
		return default;
	}

	public int GetPriceLevelUp(IDataModelEquipment equipment)
	{
		return 0;
	}

	public int GetRandomWeightsValue(int level, IGameRandom random)
	{
		return 0;
	}

	private int GetRandomValue(List<int> weights, IGameRandom random)
	{
		return 0;
	}

	private int GetExtraSellPrice(IDataModelEquipment equipment)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
