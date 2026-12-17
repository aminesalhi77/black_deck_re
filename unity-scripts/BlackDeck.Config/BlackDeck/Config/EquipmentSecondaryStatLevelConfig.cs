using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentSecondaryStatLevelConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStatLevel, IEquipmentSlotConfig
{
	[SerializeField]
	private EquipmentRarity rarity;

	[SerializeField]
	private int level;

	[SerializeField]
	private int index;

	[SerializeField]
	private int attributeLevel;

	public EquipmentRarity Rarity => EquipmentRarity.None;

	public int Level => 0;

	public int Index => 0;

	public int AttributeLevel => 0;

	public EquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot, int attributeLevel)
		: base(EquipmentSlot.None)
	{
	}
}
