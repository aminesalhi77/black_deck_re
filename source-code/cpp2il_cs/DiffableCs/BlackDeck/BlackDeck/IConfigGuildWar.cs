namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildWar
{

	public Color DrawColor
	{
		 get { } //Length: 0
	}

	public int EnergyCost
	{
		 get { } //Length: 0
	}

	public bool IsForceTwoDecks
	{
		 get { } //Length: 0
	}

	public bool IsLockPreviousWeekTab
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildWarLeague> Leagues
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildWarMapLocation> Locations
	{
		 get { } //Length: 0
	}

	public Color LossColor
	{
		 get { } //Length: 0
	}

	public string LossColorHex
	{
		 get { } //Length: 0
	}

	public IConfigGuildWarMain Main
	{
		 get { } //Length: 0
	}

	public int MaxAttacksCount
	{
		 get { } //Length: 0
	}

	public int MaxSeasonsCount
	{
		 get { } //Length: 0
	}

	public int MinDaysForSeasonReward
	{
		 get { } //Length: 0
	}

	public int MvpPlacesCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildWarReward> Rewards
	{
		 get { } //Length: 0
	}

	public int TotalDaysInSeason
	{
		 get { } //Length: 0
	}

	public Color WinColor
	{
		 get { } //Length: 0
	}

	public string WinColorHex
	{
		 get { } //Length: 0
	}

	public Color get_DrawColor() { }

	public int get_EnergyCost() { }

	public bool get_IsForceTwoDecks() { }

	public bool get_IsLockPreviousWeekTab() { }

	public IReadOnlyList<IConfigGuildWarLeague> get_Leagues() { }

	public IReadOnlyList<IConfigGuildWarMapLocation> get_Locations() { }

	public Color get_LossColor() { }

	public string get_LossColorHex() { }

	public IConfigGuildWarMain get_Main() { }

	public int get_MaxAttacksCount() { }

	public int get_MaxSeasonsCount() { }

	public int get_MinDaysForSeasonReward() { }

	public int get_MvpPlacesCount() { }

	public IReadOnlyList<IConfigGuildWarReward> get_Rewards() { }

	public int get_TotalDaysInSeason() { }

	public Color get_WinColor() { }

	public string get_WinColorHex() { }

	public IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(GuildWarLeague league, GuildWarReward rewardType) { }

	public IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(GuildWarLeague league, bool isAttack, int position) { }

	public IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(GuildWarLeague league, int position) { }

	public IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(GuildWarLeague league) { }

	public IConfigGuildWarLeague GetLeagueConfig(GuildWarLeague league) { }

	public string GetLeagueSpriteName(GuildWarLeague league) { }

	public IConfigGuildWarMapLocation GetMapLocation(GuildWarPosition position) { }

	public IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(GuildWarLeague league, GuildWarReward rewardType) { }

}

