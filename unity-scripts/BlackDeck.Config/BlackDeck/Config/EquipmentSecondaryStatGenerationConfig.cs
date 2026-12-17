using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentSecondaryStatGenerationConfigs", menuName = "ScriptableObject/Equipment/EquipmentSecondaryStatGenerationConfigs", order = 101)]
public class EquipmentSecondaryStatGenerationConfig : BaseConfig, IConfigEquipmentSecondaryStatGeneration, IAutoConfigurable
{
	[SerializeField]
	private List<RandomMultiplier> randomMultipliers;

	[SerializeField]
	private List<EquipmentSecondaryStatConfig> equipmentSecondaryStatConfigs;

	[SerializeField]
	private List<EquipmentSecondaryStatLevelConfig> equipmentSecondaryStatLevelConfigs;

	private List<EquipmentSecondaryStatLevelConfig>?[,,]? _levelMap;

	private List<EquipmentSecondaryStatConfig>?[,]? _statsMap;

	private List<EquipmentSecondaryStatConfig>?[,] StatsMap => null;

	private List<EquipmentSecondaryStatLevelConfig>?[,,] LevelMap => null;

	public int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot)
	{
		return 0;
	}

	public float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random)
	{
		return 0f;
	}

	private EquipmentSecondaryStatLevelConfig GetEquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot)
	{
		return null;
	}

	private EquipmentSecondaryStatConfig GetEquipmentSecondaryStatConfigs(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType)
	{
		return null;
	}

	private float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, IGameRandom random)
	{
		return 0f;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
