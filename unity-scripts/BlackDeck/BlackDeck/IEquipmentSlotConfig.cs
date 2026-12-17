namespace BlackDeck;

public interface IEquipmentSlotConfig
{
	bool IsEquipment { get; }

	EquipmentSlot Slot { get; }
}
