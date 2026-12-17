namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureGuildBoss : FeatureBase, IFeatureGuildBoss, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<GuildBossDifficulty, IDataModelGuildBossDifficulty>, Int32> <>9__21_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<GuildBossDifficulty, IDataModelGuildBossDifficulty>, Int32> <>9__22_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__29_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__29_1; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__29_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ChestClaim>b__29_0(IDataModelItem l) { }

		[NullableContext(0)]
		internal bool <ChestClaim>b__29_1(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <ChestClaim>b__29_2(IDataModelItem i) { }

		[NullableContext(0)]
		internal int <GetAlerts>b__22_0(KeyValuePair<GuildBossDifficulty, IDataModelGuildBossDifficulty> d) { }

		[NullableContext(0)]
		internal int <GetChestCount>b__21_0(KeyValuePair<GuildBossDifficulty, IDataModelGuildBossDifficulty> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <IsOpenState>b__0(NetworkGuildBossInfo b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GetReceivedDamage>b__0(NetworkGuildBossInfo b) { }

		[NullableContext(0)]
		internal bool <GetReceivedDamage>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <GetUserDamage>b__0(NetworkGuildBossInfo b) { }

		[NullableContext(0)]
		internal bool <GetUserDamage>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		[NullableContext(0)]
		internal bool <GetAttackedCount>b__0(NetworkGuildBossInfo b) { }

		[NullableContext(0)]
		internal bool <GetAttackedCount>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		[NullableContext(0)]
		internal bool <GetUserAttackedLast>b__0(NetworkGuildBossInfo b) { }

		[NullableContext(0)]
		internal bool <GetUserAttackedLast>b__1(NetworkGuildBossDifficulty d) { }

	}

	[CompilerGenerated]
	private struct <ChestClaim>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"chestData", "rewards"})]
		public AsyncUniTaskMethodBuilder<ValueTuple`2<IDataModelGuildBossChest, IReadOnlyList`1<IDataModelItem>>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildBoss <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public IConfigGuildBoss bossConfig; //Field offset: 0x30
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBossChestClaim> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTopUsers>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<UserDamageInfo>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildBoss <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IConfigGuildBoss guildBoss; //Field offset: 0x28
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildBossUsersDamage>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GuildBossesStateChangedAsync>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildBoss <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildBossesStateChanged> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendDamage>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Int64> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildBoss <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IConfigGuildBoss guildBoss; //Field offset: 0x28
		[Nullable(0)]
		public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x30
		public long damage; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		private int <revision>5__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultGuildBossAddDamage>> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnGuildBossesStateChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action<GuildBossType, GuildBossDifficulty> OnGuildBossChestClaimed; //Field offset: 0x18
	private IFeatureGuilds _featureGuilds; //Field offset: 0x20
	private IFeatureTimer _featureTimer; //Field offset: 0x28
	private IFeatureDecks _featureDecks; //Field offset: 0x30
	private INetworkBackendGuildsApi _backendGuildsApi; //Field offset: 0x38

	public override event Action<GuildBossType, GuildBossDifficulty> OnGuildBossChestClaimed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnGuildBossesStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureGuildBoss() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckAlreadyAttacked>b__27_0(IDeckCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetTimerTimeSpan>b__16_0(IConfigGuildBoss b) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <IsAlreadyAttacked>b__28_0(IDeckCard c) { }

	[CompilerGenerated]
	public override void add_OnGuildBossChestClaimed(Action<GuildBossType, GuildBossDifficulty> value) { }

	[CompilerGenerated]
	public override void add_OnGuildBossesStateChanged(Action value) { }

	public override bool CheckAlreadyAttacked() { }

	public override bool CheckEnergy() { }

	private void CheckGuildBossesState() { }

	[AsyncStateMachine(typeof(<ChestClaim>d__29))]
	public override UniTask<ValueTuple`2<IDataModelGuildBossChest, IReadOnlyList`1<IDataModelItem>>> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public override void DisableAlert() { }

	public override IConfigGuildBoss GetActiveGuildBoss() { }

	public override int GetAlerts() { }

	public override int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	private List<ValueTuple`4<GuildBossType, Int32, Boolean, List`1<ValueTuple`2<GuildBossDifficulty, Boolean>>>> GetBossesState() { }

	public override string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public override int GetChestCount(IConfigGuildBoss bossConfig) { }

	public override int GetEnergyCost() { }

	public override long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public override int GetRevision(IConfigGuildBoss bossConfig) { }

	public override List<NetworkGuildBossRevision> GetRevisions() { }

	private int GetStartCircleSeconds(IConfigGuildBoss bossConfig) { }

	public override TimeSpan GetTimerTimeSpan() { }

	public override TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig) { }

	[AsyncStateMachine(typeof(<GetTopUsers>d__31))]
	public override UniTask<IReadOnlyList`1<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public override NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public override long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	[AsyncStateMachine(typeof(<GuildBossesStateChangedAsync>d__42))]
	private UniTask GuildBossesStateChangedAsync(CancellationToken token) { }

	public override bool IsActiveState(IConfigGuildBoss bossConfig) { }

	public override bool IsAlert() { }

	public override bool IsAlreadyAttacked(int deckIndex) { }

	public override bool IsAlreadyAttacked(string cardId) { }

	public override bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public bool IsSupportGuilds() { }

	public override bool IsUnlockedShow() { }

	public virtual void OnInitialized() { }

	private void OnTimerUpdated() { }

	[CompilerGenerated]
	public override void remove_OnGuildBossChestClaimed(Action<GuildBossType, GuildBossDifficulty> value) { }

	[CompilerGenerated]
	public override void remove_OnGuildBossesStateChanged(Action value) { }

	[AsyncStateMachine(typeof(<SendDamage>d__30))]
	public override UniTask<Int64> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token) { }

	public override void SetUnlockedShow() { }

}

