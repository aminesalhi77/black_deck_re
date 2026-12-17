namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaPanelBattle : ArenaPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<ArenaEnemyBattleElement> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <OnRefresh>b__29_0(ArenaEnemyBattleElement x, ArenaEnemyBattleElement y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public ArenaEnemyBattleElement slot; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <OnOpen>b__1(IDataModelArenaPlayer player) { }

	}

	[CompilerGenerated]
	private struct <RefreshArenaFinish>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaPanelBattle <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private int <i>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshArenaStart>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArenaPanelBattle <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public string refreshType; //Field offset: 0x28
		[Nullable(0)]
		public Action action; //Field offset: 0x30
		private int <i>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<ArenaEnemyBattleElement> _enemiesElements; //Field offset: 0x30
	[SerializeField]
	private Transform content; //Field offset: 0x38
	[SerializeField]
	private ArenaProgressPanel arenaProgressPanel; //Field offset: 0x40
	[SerializeField]
	private TMP_Text progressResetTimeText; //Field offset: 0x48
	[SerializeField]
	private DefaultButton refreshButton; //Field offset: 0x50
	[SerializeField]
	private GameObject refreshPaidBackState; //Field offset: 0x58
	[SerializeField]
	private GameObject refreshPaidState; //Field offset: 0x60
	[SerializeField]
	private GameObject refreshFreeState; //Field offset: 0x68
	[SerializeField]
	private TMP_Text refreshPriceText; //Field offset: 0x70
	[SerializeField]
	private GameObject refreshButtonLoader; //Field offset: 0x78
	[SerializeField]
	private TimerBarUI timerFreeRefresh; //Field offset: 0x80
	[SerializeField]
	private ArenaLeagueIcon currentLeagueIcon; //Field offset: 0x88
	[SerializeField]
	private ArenaLeagueIcon nextLeagueIcon; //Field offset: 0x90
	[SerializeField]
	private GameObject nextLeagueState; //Field offset: 0x98
	[SerializeField]
	private Slider progressBar; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text progressText; //Field offset: 0xA8
	[SerializeField]
	private DownloadImage alertIcon; //Field offset: 0xB0
	private IFeatureArena _featureArena; //Field offset: 0xB8
	private IFeatureTimer _featureTimer; //Field offset: 0xC0
	private IFeatureAlerts _featureAlerts; //Field offset: 0xC8
	private IFeatureTutorial _featureTutorial; //Field offset: 0xD0
	private bool _isRefresh; //Field offset: 0xD8

	public ArenaPanelBattle() { }

	[CompilerGenerated]
	private void <OnOpen>b__23_0(bool success) { }

	[CompilerGenerated]
	private void <OnPressRefresh>b__26_0() { }

	public virtual void OnCreate() { }

	public virtual void OnOpen(ITabInfoPayload payload) { }

	public void OnPressRefresh() { }

	public virtual void OnRefresh() { }

	[AsyncStateMachine(typeof(<RefreshArenaFinish>d__28))]
	private UniTaskVoid RefreshArenaFinish(CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshArenaStart>d__27))]
	private UniTask RefreshArenaStart(Action action, string refreshType, CancellationToken token) { }

	public virtual void ResetElement() { }

	private void TimerUpdatedHandler() { }

	private void UpdateAlertState() { }

}

