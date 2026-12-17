namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WindowMahjongMiniGame : BaseWindowWithData<WindowDataMiniGame>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TweenCallback <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <AppendDealTween>b__31_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public Sequence moveInAttack; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal bool <ProcessWin>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public Sequence moveInAttack; //Field offset: 0x10
		[Nullable(0)]
		public Sequence moveOutAttack; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal bool <ProcessAttack>b__0() { }

		internal bool <ProcessAttack>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <GetOpenCardLog>d__42 : IEnumerable<MahjongLogCard>, IEnumerable, IEnumerator<MahjongLogCard>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private MahjongLogCard <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private CardMahjong excludeCard; //Field offset: 0x30
		[Nullable(0)]
		public CardMahjong <>3__excludeCard; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x40

		private override MahjongLogCard System.Collections.Generic.IEnumerator<BlackDeck.UI.MahjongLogs.MahjongLogCard>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetOpenCardLog>d__42(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<MahjongLogCard> System.Collections.Generic.IEnumerable<BlackDeck.UI.MahjongLogs.MahjongLogCard>.GetEnumerator() { }

		[DebuggerHidden]
		private override MahjongLogCard System.Collections.Generic.IEnumerator<BlackDeck.UI.MahjongLogs.MahjongLogCard>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <ProcessAttack>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public CardMiniGame attackCard; //Field offset: 0x20
		[Nullable(0)]
		public CardMahjong defenceCard; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass34_0 <>8__1; //Field offset: 0x38
		private Vector3 <baseAttackPos>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessAttackEnd>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public CardMiniGame attackCard; //Field offset: 0x20
		[Nullable(0)]
		public CardMahjong defenceCard; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private int <startPower>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessBoost>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public CardMahjong boostCard; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Transform <parent>5__2; //Field offset: 0x30
		private int <startPower>5__3; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessDeal>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessDefeat>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessWin>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowMahjongMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <reward>5__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly MahjongLogs _mahjongLogs; //Field offset: 0x120
	[SerializeField]
	private RectTransform forwardLayer; //Field offset: 0x128
	[SerializeField]
	private CanvasGroup infoPanel; //Field offset: 0x130
	[SerializeField]
	private CardMiniGame allyCard; //Field offset: 0x138
	[SerializeField]
	private CardMiniGame bossCard; //Field offset: 0x140
	[SerializeField]
	private CardMahjong[] cards; //Field offset: 0x148
	[SerializeField]
	private RectTransform infoPanelLabel; //Field offset: 0x150
	private CardMahjong _selectedCard; //Field offset: 0x158
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x160
	private IFeatureLogin _featureLogin; //Field offset: 0x168
	private Vector3 _startMainRectLocalPosition; //Field offset: 0x170
	private Vector3 _startAllyCardLocalPosition; //Field offset: 0x17C
	private Tween _infoPanelTween; //Field offset: 0x188
	private readonly List<Tween> _animations; //Field offset: 0x190
	[CompilerGenerated]
	private bool <IsBlockClickActive>k__BackingField; //Field offset: 0x198

	private bool IsBlockClickActive
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WindowMahjongMiniGame() { }

	private void AddAnimation(Tween tween) { }

	private void AllyCardClickHandler(CardMiniGame card) { }

	private void AppendDealTween(Sequence sequence, CardMiniGame card) { }

	private bool CanWin(CardMiniGame attackCard, CardMiniGame enemyCard) { }

	private void CardClickHandler(CardMahjong cardMahjong) { }

	private void FlipCards() { }

	[CompilerGenerated]
	private bool get_IsBlockClickActive() { }

	public virtual WindowType get_WindowType() { }

	[IteratorStateMachine(typeof(<GetOpenCardLog>d__42))]
	private IEnumerable<MahjongLogCard> GetOpenCardLog(CardMahjong excludeCard = null) { }

	private MahjongLogCard GetSelectCardLog(CardMahjong card) { }

	private void HideInfoPanel(bool force = false) { }

	public virtual void OnBack() { }

	private void OnBossCardClick(CardMiniGame boss) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<ProcessAttack>d__34))]
	private UniTask ProcessAttack(CardMiniGame attackCard, CardMahjong defenceCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessAttackEnd>d__35))]
	private UniTask ProcessAttackEnd(CardMiniGame attackCard, CardMahjong defenceCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessBoost>d__32))]
	private UniTask ProcessBoost(CardMahjong boostCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessDeal>d__30))]
	private UniTask ProcessDeal(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessDefeat>d__36))]
	private UniTask ProcessDefeat(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessWin>d__33))]
	private UniTask ProcessWin(CancellationToken token) { }

	private void ResetSelect() { }

	protected virtual void ResetWindow() { }

	private void SelectCard(CardMahjong card) { }

	[CompilerGenerated]
	private void set_IsBlockClickActive(bool value) { }

	private void ShakeInfoPanel() { }

	private void ShowInfoPanel(bool force = false) { }

	private void StartGame() { }

}

