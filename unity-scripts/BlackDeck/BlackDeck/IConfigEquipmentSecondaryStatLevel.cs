namespace BlackDeck;

public interface IConfigEquipmentSecondaryStatLevel : IEquipmentSlotConfig
{
	EquipmentRarity Rarity { get; }

	int Level { get; }

	int Index { get; }

	int AttributeLevel { get; }
}
