using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentPrimaryStatConfig : EquipmentSecondaryStatConfig, IConfigEquipmentPrimaryStat, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{
	[SerializeField]
	private int level;

	public int Level => 0;

	public EquipmentPrimaryStatConfig(int level, int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value)
		: base(0, EquipmentSlot.None, EquipmentAttributeType.None, 0f)
	{
	}
}
