using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentSecondaryStatConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{
	[SerializeField]
	private int rank;

	[SerializeField]
	private EquipmentAttributeType attributeType;

	[SerializeField]
	private float value;

	public int Rank => 0;

	public EquipmentAttributeType AttributeType => EquipmentAttributeType.None;

	public float Value => 0f;

	public EquipmentSecondaryStatConfig(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value)
		: base(EquipmentSlot.None)
	{
	}
}
