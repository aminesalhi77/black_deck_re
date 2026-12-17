namespace BlackDeck.Config;

public class EquipmentSecondaryStatLevelConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStatLevel, IEquipmentSlotConfig
{
	[SerializeField]
	private EquipmentRarity rarity; //Field offset: 0x18
	[SerializeField]
	private int level; //Field offset: 0x1C
	[SerializeField]
	private int index; //Field offset: 0x20
	[SerializeField]
	private int attributeLevel; //Field offset: 0x24

	public override int AttributeLevel
	{
		 get { } //Length: 8
	}

	public override int Index
	{
		 get { } //Length: 8
	}

	public override int Level
	{
		 get { } //Length: 8
	}

	public override EquipmentRarity Rarity
	{
		 get { } //Length: 8
	}

	public EquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot, int attributeLevel) { }

	public override int get_AttributeLevel() { }

	public override int get_Index() { }

	public override int get_Level() { }

	public override EquipmentRarity get_Rarity() { }

}

