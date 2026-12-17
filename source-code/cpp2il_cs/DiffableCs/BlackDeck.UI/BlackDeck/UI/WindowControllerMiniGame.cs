namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WindowControllerMiniGame : BaseWindowWithData<WindowDataMiniGame>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public TweenerCore<Vector3, Vector3, VectorOptions> moveTween; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		internal bool <ProcessMove>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		[Nullable(0)]
		public Sequence moveInAttack; //Field offset: 0x10
		[Nullable(0)]
		public Sequence moveOutAttack; //Field offset: 0x18

		public <>c__DisplayClass54_0() { }

		internal bool <ProcessAttack>b__0() { }

		internal bool <ProcessAttack>b__1() { }

	}

	[CompilerGenerated]
	private struct <CommonLootClickHandlerAsync>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public BaseLootMiniGame commonLoot; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CompleteLastStep>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public string transformationImage; //Field offset: 0x28
		[Nullable(0)]
		public IConfigLootFactorMiniGame lootFactor; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessAttack>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public CardMiniGame attackCard; //Field offset: 0x20
		[Nullable(0)]
		public CardMiniGame defenceCard; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass54_0 <>8__1; //Field offset: 0x38
		private Vector3 <baseAttackPos>5__2; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessAttackEnd>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public CardMiniGame defenceCard; //Field offset: 0x20
		[Nullable(0)]
		public CardMiniGame attackCard; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessDefeat>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessGame>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessMove>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public BattleStepMiniGame nextBattleStep; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessStep>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private BattleStepMiniGame <nextStep>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessVictory>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public WindowControllerMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float MOVE_DURATION = 2; //Field offset: 0x0
	[Header("Controller")]
	[SerializeField]
	private Transform _rootPanel; //Field offset: 0x120
	[SerializeField]
	private Transform _battlePanel; //Field offset: 0x128
	[SerializeField]
	private Transform _allyPanel; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup _infoPanel; //Field offset: 0x138
	[SerializeField]
	private RectTransform _infoPanelLabel; //Field offset: 0x140
	[SerializeField]
	private GameObject _blockRaycastPanel; //Field offset: 0x148
	[SerializeField]
	private DefaultButton _leaveButton; //Field offset: 0x150
	private CardMiniGame _allyCard; //Field offset: 0x158
	private CardMiniGame _selectedCard; //Field offset: 0x160
	private BattleStepMiniGame _currentBattleStep; //Field offset: 0x168
	private Queue<IConfigStepMiniGame> _stepQueue; //Field offset: 0x170
	private IReadOnlyList<IConfigStepMiniGame> _allSteps; //Field offset: 0x178
	private IFeatureMiniGames _featureMiniGames; //Field offset: 0x180
	private IFeatureLogin _featureLogin; //Field offset: 0x188
	private CancellationTokenSource _cancellationTokenSource; //Field offset: 0x190
	private Vector2 _startInfoPanelLabelLocalScale; //Field offset: 0x198
	private Vector2 _startRootPanelLocalPosition; //Field offset: 0x1A0
	private Tween _infoPanelTween; //Field offset: 0x1A8
	private readonly MinigameLogs _gameLog; //Field offset: 0x1B0
	private readonly List<BattleStepMiniGame> _battleSteps; //Field offset: 0x1B8
	private readonly List<Tween> _animations; //Field offset: 0x1C0
	private bool _isStepComplete; //Field offset: 0x1C8

	private bool IsBlockClickActive
	{
		private set { } //Length: 32
	}

	private bool IsFirstStep
	{
		private get { } //Length: 200
	}

	private bool IsLastStep
	{
		private get { } //Length: 80
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WindowControllerMiniGame() { }

	[CompilerGenerated]
	private IBaseWindow <Leave>g__OnShow|40_0() { }

	[CompilerGenerated]
	private bool <ProcessStep>b__44_0() { }

	private void AddAnimation(Tween tween) { }

	private bool CanWin(CardMiniGame attackCard, CardMiniGame enemyCard) { }

	private void CardClickHandler(CardMiniGame card) { }

	private void CommonLootClickHandler(BaseLootMiniGame commonLoot) { }

	[AsyncStateMachine(typeof(<CommonLootClickHandlerAsync>d__49))]
	private UniTask CommonLootClickHandlerAsync(BaseLootMiniGame commonLoot, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CompleteLastStep>d__50))]
	private UniTask CompleteLastStep(string transformationImage, IConfigLootFactorMiniGame lootFactor, CancellationToken token) { }

	private bool get_IsFirstStep() { }

	private bool get_IsLastStep() { }

	public virtual WindowType get_WindowType() { }

	private void HideInfoPanel() { }

	private void InitAllyCard(IConfigCardMiniGame cardConfig) { }

	private void Leave() { }

	private void LeaveClickHandler() { }

	public virtual void OnBack() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnDestroy() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<ProcessAttack>d__54))]
	private UniTask ProcessAttack(CardMiniGame attackCard, CardMiniGame defenceCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessAttackEnd>d__55))]
	private UniTask ProcessAttackEnd(CardMiniGame attackCard, CardMiniGame defenceCard, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessDefeat>d__47))]
	private UniTask ProcessDefeat(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessGame>d__43))]
	private UniTask ProcessGame(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessMove>d__45))]
	private UniTask ProcessMove(BattleStepMiniGame nextBattleStep, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessStep>d__44))]
	private UniTask ProcessStep(CancellationToken token) { }

	[AsyncStateMachine(typeof(<ProcessVictory>d__46))]
	private UniTask ProcessVictory(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void SelectCard(CardMiniGame card) { }

	private void set_IsBlockClickActive(bool value) { }

	private void ShakeInfoPanel() { }

	private void ShowInfoPanel() { }

}

