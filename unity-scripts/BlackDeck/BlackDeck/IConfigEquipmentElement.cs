namespace BlackDeck;

public interface IConfigEquipmentElement
{
	EquipmentSlot Slot { get; }

	string IconName { get; }

	string NameKey { get; }
}
