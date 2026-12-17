namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelArena
{

	public IDataModelArenaPlayer ActiveEnemy
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, Leagues> CompletedMissionsLeagues
	{
		 get { } //Length: 0
	}

	public int CrystalLeagueRewardPosition
	{
		 get { } //Length: 0
	}

	public int Cups
	{
		 get { } //Length: 0
	}

	public Dictionary<String, NetworkGuildInfo> GuildsShortInfo
	{
		 get { } //Length: 0
	}

	public bool IsLeaguesChanged
	{
		 get { } //Length: 0
	}

	public long LastBattleTimestamp
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelArenaPlayer> Leaderboard
	{
		 get { } //Length: 0
	}

	public Leagues League
	{
		 get { } //Length: 0
	}

	public string LeagueSeasonChestId
	{
		 get { } //Length: 0
	}

	public string ListId
	{
		 get { } //Length: 0
	}

	public int Position
	{
		 get { } //Length: 0
	}

	public int RankingLeague
	{
		 get { } //Length: 0
	}

	public int StartsCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, Leagues> UnclaimedMissionsRewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Leagues> UnclaimedRewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> WinHistory
	{
		 get { } //Length: 0
	}

	public IDataModelArenaPlayer get_ActiveEnemy() { }

	public IReadOnlyDictionary<Int32, Leagues> get_CompletedMissionsLeagues() { }

	public int get_CrystalLeagueRewardPosition() { }

	public int get_Cups() { }

	public Dictionary<String, NetworkGuildInfo> get_GuildsShortInfo() { }

	public bool get_IsLeaguesChanged() { }

	public long get_LastBattleTimestamp() { }

	public IReadOnlyList<IDataModelArenaPlayer> get_Leaderboard() { }

	public Leagues get_League() { }

	public string get_LeagueSeasonChestId() { }

	public string get_ListId() { }

	public int get_Position() { }

	public int get_RankingLeague() { }

	public int get_StartsCount() { }

	public IReadOnlyDictionary<Int32, Leagues> get_UnclaimedMissionsRewards() { }

	public IReadOnlyList<Leagues> get_UnclaimedRewards() { }

	public IReadOnlyList<String> get_WinHistory() { }

	public bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards) { }

}

