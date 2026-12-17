namespace BlackDeck;

public interface IConfigEquipmentPrimaryStatGeneration
{
	float GetValue(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType);
}
