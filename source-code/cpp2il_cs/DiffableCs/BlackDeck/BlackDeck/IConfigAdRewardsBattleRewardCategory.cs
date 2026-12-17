namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAdRewardsBattleRewardCategory
{

	public string Category
	{
		 get { } //Length: 0
	}

	public int Cooldown
	{
		 get { } //Length: 0
	}

	public int MaxConsecutiveRewards
	{
		 get { } //Length: 0
	}

	public int MaxDailyRewards
	{
		 get { } //Length: 0
	}

	public int SkipCooldown
	{
		 get { } //Length: 0
	}

	public string get_Category() { }

	public int get_Cooldown() { }

	public int get_MaxConsecutiveRewards() { }

	public int get_MaxDailyRewards() { }

	public int get_SkipCooldown() { }

}

