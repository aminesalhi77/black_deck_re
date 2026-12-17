namespace BlackDeck;

[NullableContext(1)]
public interface IConfigEquipmentSecondaryStatGeneration
{

	public int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot) { }

	public float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random) { }

}

