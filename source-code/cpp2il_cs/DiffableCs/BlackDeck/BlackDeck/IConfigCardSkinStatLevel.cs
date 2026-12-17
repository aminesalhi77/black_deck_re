namespace BlackDeck;

public interface IConfigCardSkinStatLevel
{

	public AbilityStatsType BonusStatType
	{
		 get { } //Length: 0
	}

	public float BonusStatValue
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public AbilityStatsType PrimaryStatType
	{
		 get { } //Length: 0
	}

	public float PrimaryStatValue
	{
		 get { } //Length: 0
	}

	public AbilityStatsType get_BonusStatType() { }

	public float get_BonusStatValue() { }

	public int get_Level() { }

	public AbilityStatsType get_PrimaryStatType() { }

	public float get_PrimaryStatValue() { }

}

