namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureGuildWar : FeatureBase, IFeatureGuildWar, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Int32> <>9__50_2; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelCard, Boolean> <>9__55_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelCard, Boolean> <>9__55_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelCard, Boolean> <>9__55_2; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelCard, Boolean> <>9__55_3; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IGuildWarBastionInfo, Boolean> <>9__82_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IGuildWarBastionInfo, String> <>9__82_1; //Field offset: 0x38
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__87_0; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IDataModelGuildWarDailyReward, Int64> <>9__95_1; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IDataModelGuildWarSeasonReward, Boolean> <>9__96_0; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__98_0; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__99_0; //Field offset: 0x60
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Boolean> <>9__104_1; //Field offset: 0x68
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Boolean> <>9__109_0; //Field offset: 0x70
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, NetworkGuildWarChampion> <>9__116_0; //Field offset: 0x78
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, NetworkGuildWarChampion> <>9__116_1; //Field offset: 0x80

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CalculateAltarHealth>b__99_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <CalculateDeckPower>b__98_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <CalculateUserDecksPower>b__55_0(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <CalculateUserDecksPower>b__55_1(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <CalculateUserDecksPower>b__55_2(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <CalculateUserDecksPower>b__55_3(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <CalculateWarCompleteActions>b__104_1(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal long <CheckDailyReward>b__95_1(IDataModelGuildWarDailyReward r) { }

		[NullableContext(0)]
		internal bool <CheckWeeklyReward>b__96_0(IDataModelGuildWarSeasonReward r) { }

		[NullableContext(0)]
		internal bool <FillDecks>b__82_0(IGuildWarBastionInfo b) { }

		[NullableContext(0)]
		internal string <FillDecks>b__82_1(IGuildWarBastionInfo b) { }

		[NullableContext(0)]
		internal bool <GetBastionInfos>b__87_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal int <GetGuildWarBastionScore>b__50_2(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal bool <OnTimerUpdated>b__109_0(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal NetworkGuildWarChampion <OpenGuildWarTopWarriorsPopUpAsync>b__116_0(NetworkGuildWarChampion c) { }

		[NullableContext(0)]
		internal NetworkGuildWarChampion <OpenGuildWarTopWarriorsPopUpAsync>b__116_1(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass104_0
	{
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildWarMapLocation locationConfig; //Field offset: 0x18

		public <>c__DisplayClass104_0() { }

		[NullableContext(0)]
		internal bool <CalculateWarCompleteActions>b__0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass105_0
	{
		public DateTime startTime; //Field offset: 0x10
		public DateTime endTime; //Field offset: 0x18

		public <>c__DisplayClass105_0() { }

		[NullableContext(0)]
		internal bool <GetWeek>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		public DateTime utcTime; //Field offset: 0x10
		public TimeSpan rewardTime; //Field offset: 0x18
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20

		public <>c__DisplayClass112_0() { }

		[NullableContext(0)]
		internal bool <HandleDailyRewards>b__0(NetworkGuildWarInfo wi) { }

		[NullableContext(0)]
		internal bool <HandleDailyRewards>b__1(NetworkGuildWarInfo warInfo) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_1
	{
		[Nullable(0)]
		public NetworkGuildWarInfo warInfo; //Field offset: 0x10

		public <>c__DisplayClass112_1() { }

		[NullableContext(0)]
		internal bool <HandleDailyRewards>b__2(IDataModelGuildWarDailyReward d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass113_0
	{
		public int previousWeek; //Field offset: 0x10
		public int previousIsoYear; //Field offset: 0x14
		public int currentWeek; //Field offset: 0x18
		public int currentIsoYear; //Field offset: 0x1C

		public <>c__DisplayClass113_0() { }

		[NullableContext(0)]
		internal bool <HandleWeeklyRewards>b__0(IDataModelGuildWarSeasonReward r) { }

		[NullableContext(0)]
		internal bool <HandleWeeklyRewards>b__1(IDataModelGuildWarSeasonReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		[Nullable(0)]
		public NetworkUserInfo userInfo; //Field offset: 0x10

		public <>c__DisplayClass115_0() { }

		[NullableContext(0)]
		internal bool <OpenChampionsPopUpAsync>b__0(NetworkGuildWarChampion champion) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		[NullableContext(0)]
		internal bool <GetPointsFactor>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public NetworkRequestBase2<NetworkResultGuildWarBattleResult> request; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		internal NetworkEventType <GuildWarBattleComplete>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> request; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal NetworkEventType <GuildWarGodBattleComplete>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarInfo>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public GuildWarPosition bastion; //Field offset: 0x10
		public bool isOffense; //Field offset: 0x14
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarBastionScore>b__0(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal bool <GetGuildWarBastionScore>b__1(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18

		public <>c__DisplayClass58_0() { }

		[NullableContext(0)]
		internal bool <IsCurrentWar>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		[NullableContext(0)]
		internal bool <GetEnemyGuildInfo>b__0(NetworkGuildInfo gi) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		[Nullable(0)]
		public string userId; //Field offset: 0x10
		[Nullable(0)]
		public Func<NetworkUserInfo, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass62_0() { }

		[NullableContext(0)]
		internal bool <GetEnemyGuildInfoAtUserId>b__0(NetworkGuildInfo gi) { }

		[NullableContext(0)]
		internal bool <GetEnemyGuildInfoAtUserId>b__1(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x10
		public bool isCheckEmptyWar; //Field offset: 0x18

		public <>c__DisplayClass65_0() { }

		[NullableContext(0)]
		internal bool <GetCurrentWar>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		public DateTime timeUtc; //Field offset: 0x10

		public <>c__DisplayClass66_0() { }

		[NullableContext(0)]
		internal bool <GetWar>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public string guildId; //Field offset: 0x18

		public <>c__DisplayClass70_0() { }

		[NullableContext(0)]
		internal bool <GetAllChampions>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18

		public <>c__DisplayClass74_0() { }

		[NullableContext(0)]
		internal bool <GetSelfChampion>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass80_0
	{
		public GuildWarPosition andValue; //Field offset: 0x10

		public <>c__DisplayClass80_0() { }

		[NullableContext(0)]
		internal bool <IsLockMapLocation>b__1(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		[NullableContext(0)]
		internal bool <IsCaptureBastionBattleEmpty>b__0(NetworkGuildWarInfo w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		[Nullable(0)]
		public IGuildWarBastionInfo bastionInfo; //Field offset: 0x10

		public <>c__DisplayClass82_0() { }

		[NullableContext(0)]
		internal bool <FillDecks>b__2(NetworkPlayerDeck d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(0)]
		public string userId; //Field offset: 0x10
		[Nullable(0)]
		public Func<NetworkGuildWarChampion, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass86_0() { }

		[NullableContext(0)]
		internal bool <IsCurrentWarChampion>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		[Nullable(0)]
		public string targetGuildId; //Field offset: 0x10

		public <>c__DisplayClass87_0() { }

		[NullableContext(0)]
		internal bool <GetBastionInfos>b__1(NetworkGuildWarAction wa) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass93_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarsRewardsAlert>b__0(IDataModelGuildWarDailyReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10

		public <>c__DisplayClass94_0() { }

		[NullableContext(0)]
		internal bool <IsDailyReward>b__0(IDataModelGuildWarDailyReward d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass95_0() { }

		[NullableContext(0)]
		internal bool <CheckDailyReward>b__0(IDataModelGuildWarDailyReward r) { }

	}

	[CompilerGenerated]
	private struct <CheckDailyReward>d__95 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private DataRequestGuildWarClaimDailyRewards <request>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<DataRequestGuildWarClaimDailyRewards> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckWeeklyReward>d__96 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		public bool isAddRewards; //Field offset: 0x28
		[Nullable(0)]
		private IDataModelGuildWarSeasonReward <reward>5__2; //Field offset: 0x30
		[Nullable(0)]
		private NetworkGuildWarMetadataLeaderboard <leaderboard>5__3; //Field offset: 0x38
		[Nullable(0)]
		private DataRequestGuildWarClaimWeeklyRewards <request>5__4; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<DataRequestGuildWarClaimWeeklyRewards> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimWeeklyReward>d__97 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public NetworkGuildWarMetadataLeaderboard leaderboard; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FillDecks>d__101 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<NetworkGuildWarChampion> champions; //Field offset: 0x18
		public bool attackDeck; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultDecksGet>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FillDecks>d__114 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<NetworkGuildWarChampion> championsAttack; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<NetworkGuildWarChampion> championsDefend; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultDecksGet>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FillDecks>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IGuildWarBastionInfo> bastionInfos; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultDecksGet>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetGuildLeaderboard>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<NetworkGuildWarLeaderboard>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		public int week; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGetGuildLeaderboard>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarBattleBegan>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string userIdAttacker; //Field offset: 0x28
		[Nullable(0)]
		public string userIdDefender; //Field offset: 0x30
		[Nullable(0)]
		public string userDeckIdAttacker; //Field offset: 0x38
		[Nullable(0)]
		public string userDeckIdDefender; //Field offset: 0x40
		public int userDpAttacker; //Field offset: 0x48
		public int userDpDefender; //Field offset: 0x4C
		public int position; //Field offset: 0x50
		public int battleStartDpDefender; //Field offset: 0x54
		public CancellationToken token; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarBattleComplete>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<NetworkRequestBase2`1<NetworkResultGuildWarBattleResult>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildWarAction guildWarAction; //Field offset: 0x28
		[Nullable(0)]
		public string defenderDeckId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> defenderKilledCards; //Field offset: 0x38
		public int cardsCount; //Field offset: 0x40
		public int pointsAll; //Field offset: 0x44
		public CancellationToken token; //Field offset: 0x48
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildWarBattleResult> <requestGuildWarBattleComplete>5__2; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> <>u__1; //Field offset: 0x58
		private Awaiter <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarBattleEmpty>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<NetworkGuildWarAction>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string wardId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<NetworkGuildWarAction> <sendActions>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarGodBattleBegan>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string userIdAttacker; //Field offset: 0x28
		[Nullable(0)]
		public string userIdDefender; //Field offset: 0x30
		[Nullable(0)]
		public string userDeckIdAttacker; //Field offset: 0x38
		[Nullable(0)]
		public string userDeckIdDefender; //Field offset: 0x40
		public int userDpAttacker; //Field offset: 0x48
		public int userDpDefender; //Field offset: 0x4C
		public int position; //Field offset: 0x50
		public int battleStartDpDefender; //Field offset: 0x54
		public int userAltarHpDefender; //Field offset: 0x58
		public int battleStartAltarHpDefender; //Field offset: 0x5C
		public CancellationToken token; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarGodBattleComplete>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<NetworkRequestBase2`1<NetworkResultGuildWarGodBattleResult>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public NetworkGuildWarAction guildWarAction; //Field offset: 0x28
		[Nullable(0)]
		public string defendDeckId; //Field offset: 0x30
		public int pointsAll; //Field offset: 0x38
		public int altarDamageReceived; //Field offset: 0x3C
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> <requestGuildWarBattleComplete>5__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildWarsStateChangedAsync>d__110 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public NetworkGuildWarInfo currentWar; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<DataRequestGuildWarChanged> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleDailyRewards>d__112 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass112_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<DataRequestGuildWarUpdateDailyRewards> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleWeeklyRewards>d__113 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<DataRequestGuildWarUpdateWeeklyRewards> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnGuildWarsChangedAsync>d__111 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenChampionsPopUpAsync>d__115 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string warId; //Field offset: 0x20
		[Nullable(0)]
		public string guildId; //Field offset: 0x28
		public bool isPlanningState; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		private bool <roleAction>5__2; //Field offset: 0x40
		private bool <isWar>5__3; //Field offset: 0x41
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"myGuildScore", "enemyGuildScore"})]
		private ValueTuple<Int32, Int32> <score>5__4; //Field offset: 0x44
		[Nullable(0)]
		private List<NetworkGuildWarChampion> <champions>5__5; //Field offset: 0x50
		[Nullable(0)]
		private NetworkGuildInfo <guildInfo>5__6; //Field offset: 0x58
		private Awaiter <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenGuildWarTopWarriorsPopUpAsync>d__116 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string warId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private bool <isCurrentWar>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<NetworkGuildWarChampion> <championsAttack>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerable<NetworkGuildWarChampion> <championsDefend>5__4; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SelectDeck>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x20
		public GuildWarPosition warPosition; //Field offset: 0x28
		public int slot; //Field offset: 0x2C
		public int deckIndex; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateChampions>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildWar <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> userIds; //Field offset: 0x20
		public bool autoChampions; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnDailyRewardsChanged; //Field offset: 0x10
	[CompilerGenerated]
	private NetworkGuildWarAction <CurrentBattleWarAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private NetworkGuildWarChampion <DefenderChampion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<IDataModelCard> <TestFightCards>k__BackingField; //Field offset: 0x28
	private IFeatureGuilds _featureGuilds; //Field offset: 0x30
	private IFeatureTimer _featureTimer; //Field offset: 0x38
	private IFeatureDecks _featureDecks; //Field offset: 0x40
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x48
	private IFeatureAlerts _featureAlerts; //Field offset: 0x50
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x58
	private ILocalization _localization; //Field offset: 0x60
	private DataFeatureGuildWar _dataFeatureGuildWar; //Field offset: 0x68
	private DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x70
	private INetworkBackendGuildsApi _backendGuildsApi; //Field offset: 0x78
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"championsAttack", "championsDefend"})]
	private readonly Dictionary<String, ValueTuple`2<IEnumerable`1<NetworkGuildWarChampion>, IEnumerable`1<NetworkGuildWarChampion>>> _championsCache; //Field offset: 0x80

	public override event Action OnDailyRewardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override NetworkGuildWarAction CurrentBattleWarAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override NetworkGuildWarChampion DefenderChampion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override List<IDataModelCard> TestFightCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FeatureGuildWar() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetPlanedSelfChampion>b__73_0(NetworkGuildWarChampion c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <IsLockMapLocation>b__80_0(NetworkGuildWarAction a) { }

	[CompilerGenerated]
	public override void add_OnDailyRewardsChanged(Action value) { }

	[NullableContext(0)]
	public override ValueTuple<Int32, Int32> CalculateAltarHealth(NetworkUserInfo userInfo) { }

	[NullableContext(0)]
	public override ValueTuple<Int32, Int32> CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot) { }

	[NullableContext(0)]
	public override ValueTuple<BigNumber, Int32> CalculateUserDecksPower(NetworkUserInfo userInfo) { }

	private int CalculateWarCompleteActions(string warId, IConfigGuildWarMapLocation locationConfig) { }

	public override bool CheckAlreadyAttacked() { }

	[AsyncStateMachine(typeof(<CheckDailyReward>d__95))]
	public override UniTask CheckDailyReward(CancellationToken token) { }

	public override bool CheckEnergy() { }

	private bool CheckVersion() { }

	[AsyncStateMachine(typeof(<CheckWeeklyReward>d__96))]
	[NullableContext(0)]
	public override UniTask<Boolean> CheckWeeklyReward(bool isAddRewards) { }

	[AsyncStateMachine(typeof(<ClaimWeeklyReward>d__97))]
	public override UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot) { }

	private void ClearCache() { }

	public override int ConvertPosition(GuildWarPosition warPosition, int deckIndex) { }

	[NullableContext(0)]
	public override ValueTuple<GuildWarPosition, Int32> ConvertPosition(int position) { }

	[AsyncStateMachine(typeof(<FillDecks>d__114))]
	private UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> championsAttack, IEnumerable<NetworkGuildWarChampion> championsDefend, CancellationToken token) { }

	[AsyncStateMachine(typeof(<FillDecks>d__82))]
	public override UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token) { }

	[AsyncStateMachine(typeof(<FillDecks>d__101))]
	public override UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token) { }

	[CompilerGenerated]
	public override NetworkGuildWarAction get_CurrentBattleWarAction() { }

	[CompilerGenerated]
	public override NetworkGuildWarChampion get_DefenderChampion() { }

	[CompilerGenerated]
	public override List<IDataModelCard> get_TestFightCards() { }

	private IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars guildWars) { }

	public override IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId) { }

	public override IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId) { }

	public override int GetAllPointsFromSlot(string warId) { }

	public override IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData) { }

	public override IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData) { }

	public override int GetCapturePointsFromBastion(string warId, GuildWarPosition position) { }

	public override string GetCastlePositionName(GuildWarPosition bastion) { }

	private NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars) { }

	public override NetworkGuildWarChampion GetChampion(string warId, string userId) { }

	public override DateTime GetCurrentMonday(DateTime currentDate) { }

	[NullableContext(2)]
	public override NetworkGuildWarChampion GetCurrentSelfChampion() { }

	[NullableContext(2)]
	public override NetworkGuildWarInfo GetCurrentWar(bool isCheckEmptyWar = true) { }

	public override IReadOnlyList<GuildWarDay> GetCurrentWeek() { }

	public override NetworkGuildInfo GetEnemyGuildInfo(string guildId) { }

	public override NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId) { }

	public override int GetFilledDecksCount() { }

	[AsyncStateMachine(typeof(<GetGuildLeaderboard>d__40))]
	public override UniTask<IReadOnlyList`1<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token) { }

	private IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars) { }

	public override IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId) { }

	public override int GetGuildWarBastionScore(string warId, GuildWarPosition bastion, bool isOffense) { }

	public override string GetGuildWarDayOfWeekString(string dayOfWeek) { }

	public override NetworkGuildWarInfo GetGuildWarInfo(string warId) { }

	public override string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo) { }

	private ValueTuple<Int32, Int32> GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars) { }

	[NullableContext(0)]
	public override ValueTuple<Int32, Int32> GetGuildWarScore(string warId) { }

	public override int GetGuildWarsRewardsAlert() { }

	public override string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo) { }

	public override Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopAttackers(string warId) { }

	private Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars) { }

	public override Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopDefenders(string warId) { }

	private Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars) { }

	public override string GetLeagueName(GuildWarLeague league) { }

	public override DateTime GetNextWarStartTime() { }

	public override string GetNextWarStartTimeString() { }

	private long GetNextWarStartTimeTicks() { }

	public override IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions() { }

	public override IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions() { }

	[NullableContext(2)]
	public override NetworkGuildWarChampion GetPlanedSelfChampion() { }

	private float GetPointsFactor(string warId) { }

	public override IReadOnlyList<GuildWarDay> GetPreviousWeek() { }

	public override string GetPreviousWeekDateString() { }

	public override NetworkGuildWarChampion GetSelfChampion(string warId) { }

	public override DateTime GetTime() { }

	[NullableContext(2)]
	public override NetworkGuildWarInfo GetWar(DateTime timeUtc) { }

	public override string GetWarEndTimeString(string warId) { }

	private IReadOnlyList<GuildWarDay> GetWeek(DateTime monday) { }

	[AsyncStateMachine(typeof(<GuildWarBattleBegan>d__35))]
	public override UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarBattleComplete>d__38))]
	public override UniTask<NetworkRequestBase2`1<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<String> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarBattleEmpty>d__37))]
	public override UniTask<IReadOnlyList`1<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarGodBattleBegan>d__36))]
	public override UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarGodBattleComplete>d__39))]
	public override UniTask<NetworkRequestBase2`1<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defendDeckId, int pointsAll, int altarDamageReceived, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GuildWarsStateChangedAsync>d__110))]
	[NullableContext(2)]
	private UniTask GuildWarsStateChangedAsync(NetworkGuildWarInfo currentWar, CancellationToken token) { }

	[AsyncStateMachine(typeof(<HandleDailyRewards>d__112))]
	private UniTask HandleDailyRewards(CancellationToken token) { }

	[AsyncStateMachine(typeof(<HandleWeeklyRewards>d__113))]
	private UniTask HandleWeeklyRewards(CancellationToken token) { }

	public override bool IsAlreadyAttacked(IDeckCard deckCard) { }

	public override bool IsAlreadyAttacked(int deckIndex, DeckType deckType) { }

	public override bool IsAvailableGuildWars() { }

	private bool IsCaptureBastionBattleEmpty(IConfigGuildWarMapLocation locationConfig, string warId, int emptySlots) { }

	public override bool IsCaptureBastionBattleEmpty(string warId, int position) { }

	public override bool IsCurrentWar(string warId) { }

	private bool IsCurrentWar(NetworkGuildWarInfo warInfo, bool isCheckEmptyWar = true) { }

	public override bool IsCurrentWarChampion(string userId) { }

	public override bool IsDailyReward(string warId) { }

	public override bool IsDefenderDead(NetworkGuildWarAction action) { }

	public bool IsGuildWarsOld() { }

	public override bool IsInFightAction(NetworkGuildWarAction action) { }

	public override bool IsInWar() { }

	public override bool IsLockMapLocation(GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions) { }

	private bool IsSupportGuilds() { }

	public virtual void OnDispose() { }

	private void OnGuildLeave() { }

	private void OnGuildWarDailyRewardsChanged() { }

	[AsyncStateMachine(typeof(<OnGuildWarsChangedAsync>d__111))]
	private UniTask OnGuildWarsChangedAsync(CancellationToken token) { }

	public virtual void OnInitialized() { }

	private void OnTimerUpdated() { }

	public override void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState) { }

	[AsyncStateMachine(typeof(<OpenChampionsPopUpAsync>d__115))]
	private UniTask OpenChampionsPopUpAsync(string warId, string guildId, bool isPlanningState, CancellationToken token) { }

	public override void OpenGuildWarInfoPopUp(GuildWarLeague league = 0, bool showRules = false) { }

	public override void OpenGuildWarLogPopUp(string warId) { }

	public override void OpenGuildWarTopWarriorsPopUp(string warId) { }

	[AsyncStateMachine(typeof(<OpenGuildWarTopWarriorsPopUpAsync>d__116))]
	private UniTask OpenGuildWarTopWarriorsPopUpAsync(string warId, CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnDailyRewardsChanged(Action value) { }

	[AsyncStateMachine(typeof(<SelectDeck>d__85))]
	[NullableContext(0)]
	public override UniTask<Boolean> SelectDeck(GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token) { }

	[CompilerGenerated]
	public override void set_CurrentBattleWarAction(NetworkGuildWarAction value) { }

	[CompilerGenerated]
	public override void set_DefenderChampion(NetworkGuildWarChampion value) { }

	[CompilerGenerated]
	public override void set_TestFightCards(List<IDataModelCard> value) { }

	public override void SetDisableNewWarAlert() { }

	[AsyncStateMachine(typeof(<UpdateChampions>d__56))]
	public override UniTask UpdateChampions(List<String> userIds, bool autoChampions, CancellationToken token) { }

}

