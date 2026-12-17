namespace BlackDeck.Config;

public sealed class ConfigCardSkinStatLevel : BaseConfig, IConfigCardSkinStatLevel
{
	[SerializeField]
	private int level; //Field offset: 0x18
	[SerializeField]
	private AbilityStatsType primaryStatType; //Field offset: 0x1C
	[SerializeField]
	private float primaryStatValue; //Field offset: 0x20
	[SerializeField]
	private AbilityStatsType bonusStatType; //Field offset: 0x24
	[SerializeField]
	private float bonusStatValue; //Field offset: 0x28

	public override AbilityStatsType BonusStatType
	{
		 get { } //Length: 8
	}

	public override float BonusStatValue
	{
		 get { } //Length: 8
	}

	public override int Level
	{
		 get { } //Length: 8
	}

	public override AbilityStatsType PrimaryStatType
	{
		 get { } //Length: 8
	}

	public override float PrimaryStatValue
	{
		 get { } //Length: 8
	}

	public ConfigCardSkinStatLevel() { }

	public override AbilityStatsType get_BonusStatType() { }

	public override float get_BonusStatValue() { }

	public override int get_Level() { }

	public override AbilityStatsType get_PrimaryStatType() { }

	public override float get_PrimaryStatValue() { }

}

