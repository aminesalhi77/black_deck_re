namespace BlackDeck;

public interface IConfigEquipmentLockSlot
{

	public LockSlotType LockSlotType
	{
		 get { } //Length: 0
	}

	public EquipmentSlot SlotType
	{
		 get { } //Length: 0
	}

	public int Value
	{
		 get { } //Length: 0
	}

	public LockSlotType get_LockSlotType() { }

	public EquipmentSlot get_SlotType() { }

	public int get_Value() { }

}

