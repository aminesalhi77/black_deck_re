namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleStepMiniGame : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CardMiniGame, Int32> <>9__17_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <SetupEnemiesAsync>b__17_1(CardMiniGame y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public CardMiniGame exceptCard; //Field offset: 0x10
		[Nullable(0)]
		public Func<CardMiniGame, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GrayScaleEnemiesExcept>b__0(CardMiniGame x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public Sequence showSequence; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal bool <ShowCommonLoot>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public BaseLootMiniGame selectedLoot; //Field offset: 0x10
		[Nullable(0)]
		public Func<BoostLootMiniGame, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <HideCommonLoot>b__0(BoostLootMiniGame x) { }

	}

	[CompilerGenerated]
	private struct <HideCommonLoot>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseLootMiniGame selectedLoot; //Field offset: 0x18
		[Nullable(0)]
		public BattleStepMiniGame <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupEnemiesAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleStepMiniGame <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowCommonLoot>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleStepMiniGame <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IConfigLootMiniGame> lootConfigs; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x30
		public Vector3 startPosition; //Field offset: 0x38
		public bool isTutorial; //Field offset: 0x44
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Controller")]
	[SerializeField]
	private LayoutGroup _enemyPanel; //Field offset: 0x50
	[SerializeField]
	private GameObject _lootPanel; //Field offset: 0x58
	[SerializeField]
	private LayoutGroup _baseLootRoot; //Field offset: 0x60
	private bool _isTutorial; //Field offset: 0x68
	private readonly List<BoostLootMiniGame> _commonLoot; //Field offset: 0x70
	private readonly List<CardMiniGame> _enemies; //Field offset: 0x78
	private readonly List<TutorialFingerMiniGame> _fingers; //Field offset: 0x80
	private Tween _animation; //Field offset: 0x88
	private Action<CardMiniGame> _onCardClick; //Field offset: 0x90
	private Action<BaseLootMiniGame> _onCommonLootClick; //Field offset: 0x98

	public float Height
	{
		 get { } //Length: 40
	}

	public bool IsOneEnemy
	{
		 get { } //Length: 80
	}

	public CardMiniGame LastEnemy
	{
		 get { } //Length: 84
	}

	public BattleStepMiniGame() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetupEnemiesAsync>b__17_0(CardMiniGame x) { }

	private void CardClickHandler(CardMiniGame card) { }

	private void CommonLootClickHandler(BaseLootMiniGame baseLoot) { }

	public float get_Height() { }

	public bool get_IsOneEnemy() { }

	public CardMiniGame get_LastEnemy() { }

	public void GrayScaleEnemiesExcept(CardMiniGame exceptCard) { }

	[AsyncStateMachine(typeof(<HideCommonLoot>d__23))]
	public UniTask HideCommonLoot(BaseLootMiniGame selectedLoot, CancellationToken token) { }

	public void PlayDeathAllEnemies() { }

	public virtual void ResetElement() { }

	public void SetupEnemies(IConfigStepMiniGame step, bool isTutorial, Action<CardMiniGame> onCardClick, Action<BaseLootMiniGame> onCommonLootClick) { }

	[AsyncStateMachine(typeof(<SetupEnemiesAsync>d__17))]
	private UniTaskVoid SetupEnemiesAsync(CancellationToken token) { }

	private void SetupFingerTutorial(IEnumerable<ITutorialDataMiniGame> datas) { }

	[AsyncStateMachine(typeof(<ShowCommonLoot>d__21))]
	public UniTask ShowCommonLoot(IEnumerable<IConfigLootMiniGame> lootConfigs, Vector3 startPosition, bool isTutorial, CancellationToken token) { }

}

