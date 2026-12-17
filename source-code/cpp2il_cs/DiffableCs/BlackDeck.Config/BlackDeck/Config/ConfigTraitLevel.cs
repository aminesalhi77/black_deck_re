namespace BlackDeck.Config;

public class ConfigTraitLevel : IConfigTraitLevel
{
	[FromCsv("Level")]
	[SerializeField]
	private int level; //Field offset: 0x10
	[FromCsv("Coin price")]
	[SerializeField]
	private int coinPrice; //Field offset: 0x14
	[FromCsv("StarDust price")]
	[SerializeField]
	private int starDustPrice; //Field offset: 0x18
	[FromCsv("Number of cards")]
	[SerializeField]
	private int cardsCount; //Field offset: 0x1C
	[FromCsv("Stars of cards")]
	[SerializeField]
	private int cardRank; //Field offset: 0x20
	[FromCsv("Class Points")]
	[SerializeField]
	private int classPoints; //Field offset: 0x24
	[FromCsv("Level Points")]
	[SerializeField]
	private int levelPoints; //Field offset: 0x28
	[FromCsv("Traits strength bonus")]
	[SerializeField]
	private int strengthBonus; //Field offset: 0x2C
	[FromCsv("Anti Critical Chance")]
	[SerializeField]
	private int antiCriticalChance; //Field offset: 0x30
	[FromCsv("Anti Critical Damage")]
	[SerializeField]
	private int antiCriticalDamage; //Field offset: 0x34

	public override int AntiCritChance
	{
		 get { } //Length: 8
	}

	public override int AntiCritDamage
	{
		 get { } //Length: 8
	}

	public override int CardRank
	{
		 get { } //Length: 8
	}

	public override int CardsCount
	{
		 get { } //Length: 8
	}

	public override int ClassPoints
	{
		 get { } //Length: 8
	}

	public override int CoinPrice
	{
		 get { } //Length: 8
	}

	public override int Level
	{
		 get { } //Length: 8
	}

	public override int LevelPoints
	{
		 get { } //Length: 8
	}

	public override int StarDustPrice
	{
		 get { } //Length: 8
	}

	public override int StrengthBonus
	{
		 get { } //Length: 8
	}

	public ConfigTraitLevel() { }

	public override int get_AntiCritChance() { }

	public override int get_AntiCritDamage() { }

	public override int get_CardRank() { }

	public override int get_CardsCount() { }

	public override int get_ClassPoints() { }

	public override int get_CoinPrice() { }

	public override int get_Level() { }

	public override int get_LevelPoints() { }

	public override int get_StarDustPrice() { }

	public override int get_StrengthBonus() { }

	public bool IsValid() { }

}

