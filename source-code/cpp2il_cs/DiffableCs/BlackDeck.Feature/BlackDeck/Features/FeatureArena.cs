namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureArena : FeatureBase, IFeatureArena, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelArenaLog, Boolean> <>9__68_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsUnclaimedLeagueRewards>b__68_0(IDataModelArenaLog log) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public IDataModelArena arena; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal bool <IsValidEnemies>b__0(IDataModelArenaPlayer enemy) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public Leagues league; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		[NullableContext(0)]
		internal bool <GetScore>b__0(IConfigArenaLeague l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		public Leagues league; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		[NullableContext(0)]
		internal bool <IsLeagueRewardUnclaimed>b__0(IConfigArenaLeague l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		public bool isProgressLeague; //Field offset: 0x10
		public Leagues league; //Field offset: 0x14
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IConfigArenaLeague leagueCfg; //Field offset: 0x20

		public <>c__DisplayClass73_0() { }

		internal bool <GetProgressMissions>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private struct <ClaimLeagueReward>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<LeagueReward> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x28
		public Leagues league; //Field offset: 0x30
		public bool isAutoClaim; //Field offset: 0x34
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private DataRequestArenaClaimReward <claimRewardRequest>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaClaimReward> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimMissionsRewards>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private DataRequestArenaMissionsRewardsClaim <request>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaMissionsRewardsClaim> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClearNewDefenseLogCount>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaClearNewDefense> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetPlayerInfo>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"collection", "excludeCardsAttack", "excludeCardsDefend"})]
		public ValueTuple<IEnumerable`1<IDataModelArenaPlayer>, Boolean, Boolean>[] players; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<SendGroup> <groups>5__2; //Field offset: 0x28
		private int <i>5__3; //Field offset: 0x30
		[Nullable(0)]
		private SendGroup <sendGroup>5__4; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultArenaInfo>> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaInfo> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Init>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private IDataModelTimers <timers>5__2; //Field offset: 0x30
		[Nullable(0)]
		private IDataModelArena <arena>5__3; //Field offset: 0x38
		[Nullable(0)]
		private IDataModelArenaInfo <arenaInfo>5__4; //Field offset: 0x40
		[Nullable(0)]
		private DataRequestArenaBattleComplete <request>5__5; //Field offset: 0x48
		[Nullable(0)]
		private DataRequestArenaGameLoaded <requestArenaGameLoaded>5__6; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaBattleComplete> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaGameLoaded> <>u__3; //Field offset: 0x80
		private Awaiter <>u__4; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBattleBegan>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private DataRequestArenaBattleBegan <request>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaBattleBegan> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBattleComplete>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		public bool isWin; //Field offset: 0x20
		public bool haveDeadCards; //Field offset: 0x21
		public int foilCards; //Field offset: 0x24
		public CancellationToken token; //Field offset: 0x28
		public bool isEnemyFirst; //Field offset: 0x30
		public bool isLeave; //Field offset: 0x31
		private int <cupsDelta>5__2; //Field offset: 0x34
		[Nullable(0)]
		private DataRequestArenaBattleComplete <request>5__3; //Field offset: 0x38
		[Nullable(0)]
		private ArenaVictoryDefeatWindow <victoryWindow>5__4; //Field offset: 0x40
		[Nullable(0)]
		private string <arenaListId>5__5; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaBattleComplete> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68
		[Nullable(0)]
		private Awaiter<Boolean> <>u__3; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnEnemyPressLeaders>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnEnemyPressLog>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildInfo guildInfo; //Field offset: 0x28
		public bool attackDeck; //Field offset: 0x30
		[Nullable(0)]
		public IDataModelArenaLog log; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnPlayerRankChanged>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x28
		public int rank; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshArena>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public DataRequestArenaBattleComplete requestArenaBattle; //Field offset: 0x28
		public bool autoRefresh; //Field offset: 0x30
		public bool refreshEnemies; //Field offset: 0x31
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		public string refreshType; //Field offset: 0x40
		private bool <showPreloader>5__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshArenaWithBotPreset>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public DataRequestArenaBattleComplete requestArenaBattle; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultArenaRefresh>> <>u__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaRefreshBotPreset> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshArenaWithEnemy>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public bool refreshEnemy; //Field offset: 0x28
		[Nullable(0)]
		public DataRequestArenaBattleComplete requestArenaBattle; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		public bool autoRefresh; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultArenaRefresh>> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaRefresh> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshEnemies>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshProfileEnemies>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestCheckArenaDefense>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestArenaCheckDefense> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowArenaWindow>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<IBaseWindow> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureArena <>4__this; //Field offset: 0x20
		public int beginTab; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class SendGroup
	{
		public List<String> Ids; //Field offset: 0x10
		public List<Boolean> ExсludeCardsAttack; //Field offset: 0x18
		public List<Boolean> ExсludeCardsDefend; //Field offset: 0x20

		public SendGroup() { }

	}

	[CompilerGenerated]
	private Action<Boolean> OnArenaChanged; //Field offset: 0x10
	[CompilerGenerated]
	private IDataModelArenaPlayer <EnemySelected>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <NewDefenceLogCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private InitStatus <InitializeStatus>k__BackingField; //Field offset: 0x24
	private IFeatureApplication _featureApplication; //Field offset: 0x28
	private IFeatureTimer _featureTimer; //Field offset: 0x30
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x38
	private IFeatureBattle _featureBattle; //Field offset: 0x40
	private IFeatureMissions _featureMissions; //Field offset: 0x48
	private IFeatureAdInterstitial _featureAdInterstitial; //Field offset: 0x50
	private IFeatureGuilds _featureGuilds; //Field offset: 0x58
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x60
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private DataFeatureArena _dataFeatureArena; //Field offset: 0x70
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x78
	private bool _waitAdInterstitial; //Field offset: 0x80
	private Leagues _oldLeague; //Field offset: 0x84
	[CompilerGenerated]
	private Leagues <NewLeague>k__BackingField; //Field offset: 0x88
	private float _lastRefreshTime; //Field offset: 0x8C

	public override event Action<Boolean> OnArenaChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private override IDataModelArenaPlayer EnemySelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override InitStatus InitializeStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool IsPaidRefresh
	{
		 get { } //Length: 384
	}

	public override bool IsPresetBattlesCompleted
	{
		 get { } //Length: 828
	}

	public private override int NewDefenceLogCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override Leagues NewLeague
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDataModelArenaPlayer Player
	{
		 get { } //Length: 28
	}

	public FeatureArena() { }

	[CompilerGenerated]
	private bool <OnBattleComplete>b__66_0() { }

	[CompilerGenerated]
	private void <RequestCheckArenaDefense>b__50_0(DataRequestArenaCheckDefense r) { }

	[CompilerGenerated]
	private bool <ShowArenaWindow>b__34_0() { }

	[CompilerGenerated]
	public override void add_OnArenaChanged(Action<Boolean> value) { }

	private static void AddPlayerIdToGroups(ICollection<SendGroup> groups, string id, bool excludeCardsAttack, bool excludeCardsDefend) { }

	public override void ArenaRefill() { }

	[AsyncStateMachine(typeof(<ClaimLeagueReward>d__71))]
	[NullableContext(0)]
	public override UniTask<LeagueReward> ClaimLeagueReward(Leagues league, bool isAutoClaim, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClaimMissionsRewards>d__75))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> ClaimMissionsRewards(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClearNewDefenseLogCount>d__76))]
	public override UniTask ClearNewDefenseLogCount(CancellationToken token) { }

	public override bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2) { }

	[CompilerGenerated]
	public override IDataModelArenaPlayer get_EnemySelected() { }

	[CompilerGenerated]
	public override InitStatus get_InitializeStatus() { }

	public override bool get_IsPaidRefresh() { }

	public override bool get_IsPresetBattlesCompleted() { }

	[CompilerGenerated]
	public override int get_NewDefenceLogCount() { }

	[CompilerGenerated]
	public override Leagues get_NewLeague() { }

	public override IDataModelArenaPlayer get_Player() { }

	public override IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, Boolean> predicate = null) { }

	public override NetworkGuildInfo GetGuildInfo(string playerId) { }

	public override IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, Boolean> predicate = null) { }

	public override IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, Boolean> predicate = null) { }

	[AsyncStateMachine(typeof(<GetPlayerInfo>d__59))]
	private static UniTask GetPlayerInfo(ValueTuple<IEnumerable`1<IDataModelArenaPlayer>, Boolean, Boolean>[] players, CancellationToken token) { }

	private Leagues GetProgressLeague(IDataModelMission mission) { }

	public override IEnumerable<IDataModelMission> GetProgressMissions(Leagues league, bool isProgressLeague) { }

	public override int GetScore(bool isWin, int playerRating, int enemyRating, Leagues league) { }

	public override DateTime GetTimeRanking() { }

	public override int GetUnclaimedLeagueRewardsCount() { }

	[AsyncStateMachine(typeof(<Init>d__77))]
	[NullableContext(0)]
	private UniTask<Boolean> Init(CancellationToken token) { }

	[AsyncStateMachine(typeof(<Initialize>d__49))]
	[NullableContext(0)]
	public override UniTask<Boolean> Initialize(CancellationToken token) { }

	private void InvokeArenaChanged(IEventBase eventBase) { }

	private void InvokeArenaSeasonCompleted(IEventBase eventBase) { }

	private bool IsLeagueRewardUnclaimed(IConfigArenaLeague leagueCfg) { }

	public override bool IsLeagueRewardUnclaimed(Leagues league) { }

	public override bool IsUnclaimedLeagueRewards() { }

	public override bool IsUnclaimedMissionsRewards() { }

	private static bool IsValidEnemies(IDataModelArena arena, IDataModelArenaInfo arenaInfo) { }

	public override bool IsWin(IDataModelArenaPlayer enemy) { }

	private void OnAfterInterstitial() { }

	[AsyncStateMachine(typeof(<OnBattleBegan>d__65))]
	public override UniTask OnBattleBegan(CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnBattleComplete>d__66))]
	public override UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token) { }

	public virtual void OnDispose() { }

	public override void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer) { }

	[AsyncStateMachine(typeof(<OnEnemyPressLeaders>d__63))]
	public override UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OnEnemyPressLog>d__64))]
	public override UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token) { }

	public virtual void OnInitialized() { }

	private void OnLeagueChanged(Leagues oldLeague) { }

	[AsyncStateMachine(typeof(<OnPlayerRankChanged>d__35))]
	private void OnPlayerRankChanged(int rank) { }

	[AsyncStateMachine(typeof(<RefreshArena>d__53))]
	public override UniTask<Boolean> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshArenaWithBotPreset>d__56))]
	[NullableContext(0)]
	private UniTask<Boolean> RefreshArenaWithBotPreset(DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshArenaWithEnemy>d__55))]
	[NullableContext(0)]
	private UniTask<Boolean> RefreshArenaWithEnemy(bool autoRefresh, bool refreshEnemy, DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshEnemies>d__52))]
	[NullableContext(0)]
	public override UniTask<Boolean> RefreshEnemies(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<RefreshProfileEnemies>d__54))]
	private UniTask RefreshProfileEnemies(CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnArenaChanged(Action<Boolean> value) { }

	[AsyncStateMachine(typeof(<RequestCheckArenaDefense>d__50))]
	[NullableContext(0)]
	public override UniTask<Boolean> RequestCheckArenaDefense(CancellationToken token) { }

	[CompilerGenerated]
	private void set_EnemySelected(IDataModelArenaPlayer value) { }

	[CompilerGenerated]
	private void set_InitializeStatus(InitStatus value) { }

	[CompilerGenerated]
	private void set_NewDefenceLogCount(int value) { }

	[CompilerGenerated]
	public override void set_NewLeague(Leagues value) { }

	[AsyncStateMachine(typeof(<ShowArenaWindow>d__34))]
	public override UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0) { }

}

