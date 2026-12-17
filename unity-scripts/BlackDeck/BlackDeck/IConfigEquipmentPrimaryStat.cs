namespace BlackDeck;

public interface IConfigEquipmentPrimaryStat : IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{
	int Level { get; }
}
