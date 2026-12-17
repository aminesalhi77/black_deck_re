using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class SlotMultiplierConfig
{
	[SerializeField]
	[FromCsv("Slot")]
	private EquipmentSlot slot;

	[FromCsv("Slot multiplier")]
	[SerializeField]
	private float multiplier;

	public EquipmentSlot Slot => EquipmentSlot.None;

	public float Multiplier => 0f;
}
