using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentLockSlotConfig : IConfigEquipmentLockSlot
{
	[SerializeField]
	internal EquipmentSlot slotType;

	[SerializeField]
	internal ConfigEnums.LockSlotType lockSlotType;

	[SerializeField]
	internal int value;

	EquipmentSlot IConfigEquipmentLockSlot.SlotType => EquipmentSlot.None;

	ConfigEnums.LockSlotType IConfigEquipmentLockSlot.LockSlotType => ConfigEnums.LockSlotType.Unlock;

	int IConfigEquipmentLockSlot.Value => 0;
}
