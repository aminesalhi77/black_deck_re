namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MarketWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <LootRefreshFinish>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MarketWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LootRefreshStart>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MarketWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public Action action; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private TimerBarUI timerRefresh; //Field offset: 0x120
	[SerializeField]
	private Transform contentRoot; //Field offset: 0x128
	[SerializeField]
	private ScrollRect scroll; //Field offset: 0x130
	[SerializeField]
	[Space]
	private DefaultButton refreshButton; //Field offset: 0x138
	[SerializeField]
	private TMP_Text refreshButtonText; //Field offset: 0x140
	[SerializeField]
	private GameObject refreshButtonLoader; //Field offset: 0x148
	private readonly List<MarketSlotElement> _slots; //Field offset: 0x150
	private bool _isRefresh; //Field offset: 0x158
	private IFeatureResources _featureResources; //Field offset: 0x160
	private IFeatureMarket _featureMarket; //Field offset: 0x168
	private IFeatureAlerts _featureAlerts; //Field offset: 0x170
	private IFeatureTimer _featureTimer; //Field offset: 0x178

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MarketWindow() { }

	[CompilerGenerated]
	private void <OnLootRefresh>b__21_0() { }

	[CompilerGenerated]
	private void <OnPressRefresh>b__27_0() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<LootRefreshFinish>d__23))]
	private UniTaskVoid LootRefreshFinish(CancellationToken token) { }

	private void LootRefreshLoot() { }

	[AsyncStateMachine(typeof(<LootRefreshStart>d__22))]
	private UniTask LootRefreshStart(Action action, CancellationToken token) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	private void OnLootRefresh() { }

	protected virtual void OnOpen() { }

	public void OnPressRefresh() { }

	private void ResourceCountChanged() { }

	private void UpdateRefreshText() { }

	private void UpdateTimer() { }

}

