namespace BlackDeck.Config;

public class EquipmentRarityConfig : IEquipmentRarityConfig
{
	[SerializeField]
	private EquipmentRarity rarity; //Field offset: 0x10
	[SerializeField]
	private Color mainColor; //Field offset: 0x14
	[SerializeField]
	private Color backGroundColor; //Field offset: 0x24

	public override Color BackGroundColor
	{
		 get { } //Length: 12
	}

	public override Color MainColor
	{
		 get { } //Length: 12
	}

	public EquipmentRarity Rarity
	{
		 get { } //Length: 8
	}

	public EquipmentRarityConfig() { }

	public override Color get_BackGroundColor() { }

	public override Color get_MainColor() { }

	public EquipmentRarity get_Rarity() { }

}

