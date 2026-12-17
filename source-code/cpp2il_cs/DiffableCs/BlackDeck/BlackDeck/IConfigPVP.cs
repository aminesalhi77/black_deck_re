namespace BlackDeck;

[NullableContext(1)]
public interface IConfigPVP
{

	public IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps
	{
		 get { } //Length: 0
	}

	public int ArenaRankingUpdateHours
	{
		 get { } //Length: 0
	}

	public int DailyLossesCount
	{
		 get { } //Length: 0
	}

	public int DurationRanking
	{
		 get { } //Length: 0
	}

	public float EnemiesRefreshDelay
	{
		 get { } //Length: 0
	}

	public int EnemyIdsBufferCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities
	{
		 get { } //Length: 0
	}

	public float FakeEquipmentLevelFactor
	{
		 get { } //Length: 0
	}

	public int FakeEquipmentLevelValue
	{
		 get { } //Length: 0
	}

	public float FakeEquipmentRankFactor
	{
		 get { } //Length: 0
	}

	public float FakeEquipmentRarityFactor
	{
		 get { } //Length: 0
	}

	public float FakeLevelRandomFactor
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> FakeSets
	{
		 get { } //Length: 0
	}

	public float FirstMult
	{
		 get { } //Length: 0
	}

	public float GenerateBotBasePower
	{
		 get { } //Length: 0
	}

	public float GenerateBotTransitionValue
	{
		 get { } //Length: 0
	}

	public int LeagueLastCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> LeaguePoints
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigArenaLeague> Leagues
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> LeaguesLevel
	{
		 get { } //Length: 0
	}

	public IDataLoots LeaguesLoot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Double> LeaguesPower
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> LeaguesRating
	{
		 get { } //Length: 0
	}

	public float LowerShiftLimit
	{
		 get { } //Length: 0
	}

	public int MatchmakingCount
	{
		 get { } //Length: 0
	}

	public string MatchmakingStart
	{
		 get { } //Length: 0
	}

	public int MaxLogsCount
	{
		 get { } //Length: 0
	}

	public float MaxPowerMultiplier
	{
		 get { } //Length: 0
	}

	public float MinPowerMultiplier
	{
		 get { } //Length: 0
	}

	public int RatingBottomLine
	{
		 get { } //Length: 0
	}

	public int RefreshCost
	{
		 get { } //Length: 0
	}

	public int RefreshHistoryCount
	{
		 get { } //Length: 0
	}

	public float SecondMult
	{
		 get { } //Length: 0
	}

	public bool SeparateRanking
	{
		 get { } //Length: 0
	}

	public int SeparateRankingSeconds
	{
		 get { } //Length: 0
	}

	public int StartCups
	{
		 get { } //Length: 0
	}

	public float UpperShiftLimit
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> UserNames
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigArenaLeagueDp> get_ArenaLeagueDps() { }

	public int get_ArenaRankingUpdateHours() { }

	public int get_DailyLossesCount() { }

	public int get_DurationRanking() { }

	public float get_EnemiesRefreshDelay() { }

	public int get_EnemyIdsBufferCount() { }

	public IReadOnlyList<IPVPFakeCardRarities> get_FakeCardRarities() { }

	public float get_FakeEquipmentLevelFactor() { }

	public int get_FakeEquipmentLevelValue() { }

	public float get_FakeEquipmentRankFactor() { }

	public float get_FakeEquipmentRarityFactor() { }

	public float get_FakeLevelRandomFactor() { }

	public IReadOnlyList<String> get_FakeSets() { }

	public float get_FirstMult() { }

	public float get_GenerateBotBasePower() { }

	public float get_GenerateBotTransitionValue() { }

	public int get_LeagueLastCount() { }

	public IReadOnlyList<Int32> get_LeaguePoints() { }

	public IReadOnlyList<IConfigArenaLeague> get_Leagues() { }

	public IReadOnlyList<Int32> get_LeaguesLevel() { }

	public IDataLoots get_LeaguesLoot() { }

	public IReadOnlyList<Double> get_LeaguesPower() { }

	public IReadOnlyList<Int32> get_LeaguesRating() { }

	public float get_LowerShiftLimit() { }

	public int get_MatchmakingCount() { }

	public string get_MatchmakingStart() { }

	public int get_MaxLogsCount() { }

	public float get_MaxPowerMultiplier() { }

	public float get_MinPowerMultiplier() { }

	public int get_RatingBottomLine() { }

	public int get_RefreshCost() { }

	public int get_RefreshHistoryCount() { }

	public float get_SecondMult() { }

	public bool get_SeparateRanking() { }

	public int get_SeparateRankingSeconds() { }

	public int get_StartCups() { }

	public float get_UpperShiftLimit() { }

	public IReadOnlyList<String> get_UserNames() { }

	public string GetArenaSeasonChest(Leagues league) { }

	public IConfigArenaLeague GetLeague(Leagues league) { }

	public Leagues GetLeague(int cups) { }

}

