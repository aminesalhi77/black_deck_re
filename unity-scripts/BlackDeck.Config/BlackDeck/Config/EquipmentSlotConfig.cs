using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public abstract class EquipmentSlotConfig : IEquipmentSlotConfig
{
	[SerializeField]
	private EquipmentSlot slot;

	private bool? _isEquipment;

	public bool IsEquipment => false;

	public EquipmentSlot Slot => EquipmentSlot.None;

	protected EquipmentSlotConfig(EquipmentSlot slot)
	{
	}

	public bool IsCheckSlot(EquipmentSlot checkSlot)
	{
		return false;
	}
}
