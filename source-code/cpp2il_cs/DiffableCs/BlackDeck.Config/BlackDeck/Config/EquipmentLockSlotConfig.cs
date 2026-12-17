namespace BlackDeck.Config;

public class EquipmentLockSlotConfig : IConfigEquipmentLockSlot
{
	[SerializeField]
	internal EquipmentSlot slotType; //Field offset: 0x10
	[SerializeField]
	internal LockSlotType lockSlotType; //Field offset: 0x14
	[SerializeField]
	internal int value; //Field offset: 0x18

	private override LockSlotType BlackDeck.IConfigEquipmentLockSlot.LockSlotType
	{
		private get { } //Length: 8
	}

	private override EquipmentSlot BlackDeck.IConfigEquipmentLockSlot.SlotType
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigEquipmentLockSlot.Value
	{
		private get { } //Length: 8
	}

	public EquipmentLockSlotConfig() { }

	private override LockSlotType BlackDeck.IConfigEquipmentLockSlot.get_LockSlotType() { }

	private override EquipmentSlot BlackDeck.IConfigEquipmentLockSlot.get_SlotType() { }

	private override int BlackDeck.IConfigEquipmentLockSlot.get_Value() { }

}

