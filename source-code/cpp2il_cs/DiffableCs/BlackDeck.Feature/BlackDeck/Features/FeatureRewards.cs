namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureRewards : FeatureBase, IFeatureUpdate, IFeature, IFeatureRewards
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__35_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Boolean> <>9__44_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Boolean> <>9__48_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__53_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <BlackDeck.IFeatureRewards.ClaimActivityReward>b__44_0() { }

		internal bool <BlackDeck.IFeatureRewards.ClaimDailyReward>b__35_0() { }

		internal bool <LoadActivityRewardTime>b__48_0() { }

		[NullableContext(0)]
		internal bool <RemoveDisableInterstitialAds>b__53_0(IDataModelItem r) { }

	}

	[CompilerGenerated]
	private struct <BlackDeck-IFeatureRewards-ClaimActivityReward>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		public int index; //Field offset: 0x20
		[Nullable(0)]
		public FeatureRewards <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private ClaimActivityRewardRequest <claimActivityRewardRequest>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ClaimActivityRewardRequest> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <BlackDeck-IFeatureRewards-ClaimDailyReward>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private ClaimDailyRewardRequest <claimDailyRewardRequest>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ClaimDailyRewardRequest> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadActivityRewardTime>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureRewards <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string ActivityRewardTimeKey = "ActivityRewardTime"; //Field offset: 0x0
	private const int SaveActivityRewardSeconds = 5; //Field offset: 0x0
	private double _activityRewardTime; //Field offset: 0x10
	private long _activityRewardChangedCounter; //Field offset: 0x18
	private long _activityRewardSaveCounter; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnClaimDailyReward; //Field offset: 0x28
	[CompilerGenerated]
	private Action OnResetActivityRewards; //Field offset: 0x30
	[CompilerGenerated]
	private Action OnClaimActivityReward; //Field offset: 0x38
	[CompilerGenerated]
	private Action OnActivityRewardTimerChanged; //Field offset: 0x40
	[CompilerGenerated]
	private Action OnActivityRewardReady; //Field offset: 0x48

	public override event Action OnActivityRewardReady
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnActivityRewardTimerChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnClaimActivityReward
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnClaimDailyReward
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnResetActivityRewards
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private override IReadOnlyList<IActivityRewardConfig> BlackDeck.IFeatureRewards.ActivityRewardConfigs
	{
		private get { } //Length: 292
	}

	private override IReadOnlyList<IDataModelRewardActivity> BlackDeck.IFeatureRewards.ActivityRewards
	{
		private get { } //Length: 176
	}

	private override int BlackDeck.IFeatureRewards.CurrentDailyRewardDay
	{
		private get { } //Length: 176
	}

	private override IReadOnlyList<IDataModelRewardDaily> BlackDeck.IFeatureRewards.DailyRewards
	{
		private get { } //Length: 176
	}

	private override int BlackDeck.IFeatureRewards.DailyRewardsBlockDays
	{
		private get { } //Length: 372
	}

	private override int BlackDeck.IFeatureRewards.DailyRewardsLineDays
	{
		private get { } //Length: 368
	}

	private override bool BlackDeck.IFeatureRewards.IsAvailableDailyReward
	{
		private get { } //Length: 192
	}

	public FeatureRewards() { }

	[CompilerGenerated]
	public override void add_OnActivityRewardReady(Action value) { }

	[CompilerGenerated]
	public override void add_OnActivityRewardTimerChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnClaimActivityReward(Action value) { }

	[CompilerGenerated]
	public override void add_OnClaimDailyReward(Action value) { }

	[CompilerGenerated]
	public override void add_OnResetActivityRewards(Action value) { }

	public void AddActiveRewardTime(TimeSpan timeSpan) { }

	[AsyncStateMachine(typeof(<BlackDeck-IFeatureRewards-ClaimActivityReward>d__44))]
	private override UniTask<IReadOnlyList`1<IDataModelItem>> BlackDeck.IFeatureRewards.ClaimActivityReward(int index, CancellationToken token) { }

	private override UniTask<IReadOnlyList`1<IDataModelItem>> BlackDeck.IFeatureRewards.ClaimActivityRewardNow(int index, CancellationToken token) { }

	[AsyncStateMachine(typeof(<BlackDeck-IFeatureRewards-ClaimDailyReward>d__35))]
	private override UniTask<IReadOnlyList`1<IDataModelItem>> BlackDeck.IFeatureRewards.ClaimDailyReward(CancellationToken token) { }

	private override IReadOnlyList<IActivityRewardConfig> BlackDeck.IFeatureRewards.get_ActivityRewardConfigs() { }

	private override IReadOnlyList<IDataModelRewardActivity> BlackDeck.IFeatureRewards.get_ActivityRewards() { }

	private override int BlackDeck.IFeatureRewards.get_CurrentDailyRewardDay() { }

	private override IReadOnlyList<IDataModelRewardDaily> BlackDeck.IFeatureRewards.get_DailyRewards() { }

	private override int BlackDeck.IFeatureRewards.get_DailyRewardsBlockDays() { }

	private override int BlackDeck.IFeatureRewards.get_DailyRewardsLineDays() { }

	private override bool BlackDeck.IFeatureRewards.get_IsAvailableDailyReward() { }

	private override int BlackDeck.IFeatureRewards.GetActivityRewardCount() { }

	private override TimeSpan BlackDeck.IFeatureRewards.GetActivityRewardNextTime() { }

	private override bool BlackDeck.IFeatureRewards.IsAvailableActivityReward(int index) { }

	public override IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs) { }

	public override DateTime GetActivityRewardsResetTime() { }

	public override IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank) { }

	private void InvokeClaimActivityReward() { }

	private void InvokeClaimDailyReward() { }

	private void InvokeResetActivityRewards() { }

	[AsyncStateMachine(typeof(<LoadActivityRewardTime>d__48))]
	private UniTask LoadActivityRewardTime(CancellationToken token) { }

	public override IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override void OnUpdate(float deltaTime) { }

	[CompilerGenerated]
	public override void remove_OnActivityRewardReady(Action value) { }

	[CompilerGenerated]
	public override void remove_OnActivityRewardTimerChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnClaimActivityReward(Action value) { }

	[CompilerGenerated]
	public override void remove_OnClaimDailyReward(Action value) { }

	[CompilerGenerated]
	public override void remove_OnResetActivityRewards(Action value) { }

	public override IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards) { }

	private void SaveActivityRewardTime() { }

	public override IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

}

