namespace BlackDeck;

public interface IConfigGuildWarMain
{

	public int AttackCooldown
	{
		 get { } //Length: 0
	}

	public int Champions
	{
		 get { } //Length: 0
	}

	public DateTime DailyRewardUpdateTime
	{
		 get { } //Length: 0
	}

	public DateTime LeaderboardUpdateTime
	{
		 get { } //Length: 0
	}

	public int MinChampsForWar
	{
		 get { } //Length: 0
	}

	public int SlotPoints
	{
		 get { } //Length: 0
	}

	public DateTime WarCycleTime
	{
		 get { } //Length: 0
	}

	public DateTime WarEndTime
	{
		 get { } //Length: 0
	}

	public DateTime WarStartTime
	{
		 get { } //Length: 0
	}

	public int get_AttackCooldown() { }

	public int get_Champions() { }

	public DateTime get_DailyRewardUpdateTime() { }

	public DateTime get_LeaderboardUpdateTime() { }

	public int get_MinChampsForWar() { }

	public int get_SlotPoints() { }

	public DateTime get_WarCycleTime() { }

	public DateTime get_WarEndTime() { }

	public DateTime get_WarStartTime() { }

}

