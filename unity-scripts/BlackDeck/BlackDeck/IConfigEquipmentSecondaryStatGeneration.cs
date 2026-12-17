namespace BlackDeck;

public interface IConfigEquipmentSecondaryStatGeneration
{
	float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random);

	int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot);
}
