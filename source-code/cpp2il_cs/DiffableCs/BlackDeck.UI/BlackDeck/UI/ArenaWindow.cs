namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class ArenaWindow : BaseWindowWithData<ArenaWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public IBaseWindow popup; //Field offset: 0x10
		[Nullable(0)]
		public ArenaWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal bool <ForceClaimLeagueReward>b__0() { }

		internal bool <ForceClaimLeagueReward>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public IBaseWindow popup; //Field offset: 0x10
		[Nullable(0)]
		public ArenaWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal bool <ClaimMissionsRewards>b__0() { }

		internal bool <ClaimMissionsRewards>b__1() { }

	}

	[CompilerGenerated]
	private struct <ClaimLeagueRewardAndMissionsRewards>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimMissionsRewards>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass22_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ForceClaimLeagueReward>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x28
		private Leagues <unclaimedLeagueReward>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<LeagueReward> <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Controller")]
	[SerializeField]
	private ArenaPanel[] panels; //Field offset: 0x120
	[SerializeField]
	private ArenaPanelPlayerInfo panelInfo; //Field offset: 0x128
	[SerializeField]
	private TabsPanel tabs; //Field offset: 0x130
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x138
	[SerializeField]
	private TimerBarUI timerRanking; //Field offset: 0x140
	private IFeatureArena _featureArena; //Field offset: 0x148
	private IFeatureAlerts _featureAlerts; //Field offset: 0x150
	private IFeatureTimer _featureTimer; //Field offset: 0x158
	private IFeatureMail _featureMail; //Field offset: 0x160
	private IFeatureGuilds _featureGuilds; //Field offset: 0x168
	private IFeaturePlayer _featurePlayer; //Field offset: 0x170
	private IFeatureBattle _featureBattle; //Field offset: 0x178
	private bool _isOpen; //Field offset: 0x180

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArenaWindow() { }

	[CompilerGenerated]
	internal static void <OnPlayerIsBannedChanged>g__Action|37_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void CheckClaimMissionsRewards() { }

	[AsyncStateMachine(typeof(<ClaimLeagueRewardAndMissionsRewards>d__23))]
	private UniTaskVoid ClaimLeagueRewardAndMissionsRewards(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClaimMissionsRewards>d__22))]
	private UniTask ClaimMissionsRewards(CancellationToken token) { }

	private void EnterToWindow() { }

	[AsyncStateMachine(typeof(<ForceClaimLeagueReward>d__21))]
	private UniTask ForceClaimLeagueReward(CancellationToken token) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnDayCircleChanged() { }

	public void OnInfoTap() { }

	private void OnLeagueInfo() { }

	protected virtual void OnOpen() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnRefresh(bool updateUI) { }

	private void OnTabSelected(TabInfo tabInfo) { }

	public virtual void OnVisible() { }

	public void OpenShop() { }

	protected virtual void ResetWindow() { }

	public void SelectTab(int index) { }

	public void SelectTabLeague(bool isNextLeague) { }

	private void TimerUpdatedHandler() { }

}

