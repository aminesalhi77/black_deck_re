namespace BlackDeck;

public interface IConfigEquipmentSecondaryStat : IEquipmentSlotConfig
{
	int Rank { get; }

	EquipmentAttributeType AttributeType { get; }

	float Value { get; }
}
