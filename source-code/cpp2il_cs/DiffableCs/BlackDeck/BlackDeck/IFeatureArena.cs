namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureArena : IFeature
{
	[NullableContext(0)]
	internal enum InitStatus
	{
		None = 0,
		Fail = 1,
		InProgress = 2,
		Done = 3,
	}


	public event Action<Boolean> OnArenaChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IDataModelArenaPlayer EnemySelected
	{
		 get { } //Length: 0
	}

	public InitStatus InitializeStatus
	{
		 get { } //Length: 0
	}

	public bool IsPaidRefresh
	{
		 get { } //Length: 0
	}

	public bool IsPresetBattlesCompleted
	{
		 get { } //Length: 0
	}

	public int NewDefenceLogCount
	{
		 get { } //Length: 0
	}

	public Leagues NewLeague
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDataModelArenaPlayer Player
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnArenaChanged(Action<Boolean> value) { }

	public void ArenaRefill() { }

	[NullableContext(0)]
	public UniTask<LeagueReward> ClaimLeagueReward(Leagues league, bool isAutoClaim, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimMissionsRewards(CancellationToken token) { }

	public UniTask ClearNewDefenseLogCount(CancellationToken token) { }

	public bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2) { }

	public IDataModelArenaPlayer get_EnemySelected() { }

	public InitStatus get_InitializeStatus() { }

	public bool get_IsPaidRefresh() { }

	public bool get_IsPresetBattlesCompleted() { }

	public int get_NewDefenceLogCount() { }

	public Leagues get_NewLeague() { }

	public IDataModelArenaPlayer get_Player() { }

	public IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, Boolean> predicate = null) { }

	public NetworkGuildInfo GetGuildInfo(string playerId) { }

	public IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, Boolean> predicate = null) { }

	public IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, Boolean> predicate = null) { }

	public IEnumerable<IDataModelMission> GetProgressMissions(Leagues league, bool isProgressLeague) { }

	public int GetScore(bool isWin, int playerRating, int enemyRating, Leagues league) { }

	public DateTime GetTimeRanking() { }

	public int GetUnclaimedLeagueRewardsCount() { }

	[NullableContext(0)]
	public UniTask<Boolean> Initialize(CancellationToken token) { }

	public bool IsLeagueRewardUnclaimed(Leagues league) { }

	public bool IsUnclaimedLeagueRewards() { }

	public bool IsUnclaimedMissionsRewards() { }

	public bool IsWin(IDataModelArenaPlayer enemy) { }

	public UniTask OnBattleBegan(CancellationToken token) { }

	public UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token) { }

	public void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer) { }

	public UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token) { }

	public UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token) { }

	public UniTask<Boolean> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> RefreshEnemies(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public void remove_OnArenaChanged(Action<Boolean> value) { }

	[NullableContext(0)]
	public UniTask<Boolean> RequestCheckArenaDefense(CancellationToken token) { }

	public void set_NewLeague(Leagues value) { }

	public UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0) { }

}

