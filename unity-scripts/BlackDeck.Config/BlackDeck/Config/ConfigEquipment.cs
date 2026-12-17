using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "EquipmentConfig", menuName = "ScriptableObject/Equipment/EquipmentConfig", order = 101)]
public class ConfigEquipment : BaseConfig, IConfigEquipment
{
	[SerializeField]
	private SetEquipmentConfigs setEquipmentConfig;

	[SerializeField]
	private EquipmentPrimaryStatGenerationConfig equipmentPrimaryStatGenerationConfig;

	[SerializeField]
	private EquipmentSecondaryStatGenerationConfig equipmentSecondaryStatGenerationConfig;

	[SerializeField]
	private ItemGenerationDefinitionsConfig itemGenerationDefinitionsConfig;

	[SerializeField]
	private ItemGenerationWeightsConfig itemGenerationWeights;

	[SerializeField]
	private EquipmentTableConfig equipmentTableConfig;

	[SerializeField]
	private int maxSlots;

	[SerializeField]
	private List<string> notStackTags;

	[SerializeField]
	private List<string> notHeroTags;

	[SerializeField]
	private List<EquipmentRarityConfig> rarityConfigs;

	[SerializeField]
	private List<EquipmentLockSlotConfig> lockSlotConfigs;

	[SerializeField]
	private List<int> upgradeOptionsLockByRank;

	public IConfigsSetEquipment SetEquipmentConfig => null;

	public IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig => null;

	public IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs => null;

	public IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig => null;

	public IConfigItemGenerationWeights ItemGenerationWeights => null;

	public IConfigEquipmentTable EquipmentTableConfig => null;

	public int MaxSlots => 0;

	public IReadOnlyList<string> NotStackTags => null;

	public IReadOnlyList<string> NotHeroTags => null;

	public IReadOnlyList<int> UpgradeOptionsLockByRank => null;

	public IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity)
	{
		return null;
	}

	public IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot)
	{
		return null;
	}
}
