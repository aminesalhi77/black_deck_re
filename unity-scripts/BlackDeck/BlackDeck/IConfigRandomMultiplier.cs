namespace BlackDeck;

public interface IConfigRandomMultiplier
{
	EquipmentAttributeType AttributeType { get; }

	float Min { get; }

	float Max { get; }
}
