namespace BlackDeck.Config;

public class ConfigGodsUpgradeLevel
{
	[FromCsv("%Level")]
	[SerializeField]
	private int level; //Field offset: 0x10
	[FromCsv("Price")]
	[SerializeField]
	private int price; //Field offset: 0x14
	[FromCsv("Reward")]
	[SerializeField]
	private int reward; //Field offset: 0x18
	[FromCsv("StrengthMultipl")]
	[SerializeField]
	private float strengthMultiplier; //Field offset: 0x1C
	[FromCsv("GlobalStrengthMultipl")]
	[SerializeField]
	private float globalStrengthMultiplier; //Field offset: 0x20

	public float GlobalStrengthMultipl
	{
		 get { } //Length: 8
	}

	public int Price
	{
		 get { } //Length: 8
	}

	public int Reward
	{
		 get { } //Length: 8
	}

	public float StrengthMultiplier
	{
		 get { } //Length: 8
	}

	public ConfigGodsUpgradeLevel() { }

	public float get_GlobalStrengthMultipl() { }

	public int get_Price() { }

	public int get_Reward() { }

	public float get_StrengthMultiplier() { }

}

