namespace BlackDeck;

public interface IConfigEquipmentSecondaryStatLevel : IEquipmentSlotConfig
{

	public int AttributeLevel
	{
		 get { } //Length: 0
	}

	public int Index
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public EquipmentRarity Rarity
	{
		 get { } //Length: 0
	}

	public int get_AttributeLevel() { }

	public int get_Index() { }

	public int get_Level() { }

	public EquipmentRarity get_Rarity() { }

}

