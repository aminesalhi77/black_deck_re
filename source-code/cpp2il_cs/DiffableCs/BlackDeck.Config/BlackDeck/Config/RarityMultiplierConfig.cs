namespace BlackDeck.Config;

public class RarityMultiplierConfig
{
	[FromCsv("Rarity")]
	[SerializeField]
	private EquipmentRarity rarity; //Field offset: 0x10
	[FromCsv("Rarity multiplier")]
	[SerializeField]
	private float multiplier; //Field offset: 0x14

	public float Multiplier
	{
		 get { } //Length: 8
	}

	public EquipmentRarity Rarity
	{
		 get { } //Length: 8
	}

	public RarityMultiplierConfig() { }

	public float get_Multiplier() { }

	public EquipmentRarity get_Rarity() { }

}

