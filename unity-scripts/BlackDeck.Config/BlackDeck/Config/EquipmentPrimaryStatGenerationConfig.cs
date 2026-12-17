using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentPrimaryStatGenerationConfig", menuName = "ScriptableObject/Equipment/EquipmentPrimaryStatGenerationConfig", order = 101)]
public class EquipmentPrimaryStatGenerationConfig : BaseConfig, IConfigEquipmentPrimaryStatGeneration, IAutoConfigurable
{
	[SerializeField]
	private List<EquipmentPrimaryStatConfig> equipmentPrimaryStatConfigs;

	private List<EquipmentPrimaryStatConfig>?[,,]? _statsMap;

	private List<EquipmentPrimaryStatConfig>?[,,] StatsMap => null;

	public float GetValue(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType)
	{
		return 0f;
	}

	private EquipmentPrimaryStatConfig GetEquipmentPrimaryStatConfig(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
