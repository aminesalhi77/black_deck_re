namespace BlackDeck;

public interface IConfigEquipmentLockSlot
{
	EquipmentSlot SlotType { get; }

	ConfigEnums.LockSlotType LockSlotType { get; }

	int Value { get; }
}
