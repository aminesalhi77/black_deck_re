namespace BlackDeck;

public interface IEquipmentSlotConfig
{

	public bool IsEquipment
	{
		 get { } //Length: 0
	}

	public EquipmentSlot Slot
	{
		 get { } //Length: 0
	}

	public bool get_IsEquipment() { }

	public EquipmentSlot get_Slot() { }

}

