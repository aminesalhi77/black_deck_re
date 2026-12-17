namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TempleRaidingWindow : BaseWindowWithData<LiveOpsWindowData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<TempleRaidingItem, RectInt> <>9__39_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<TempleRaidingItem, RectInt> <>9__54_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__56_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<TempleRaidingItem, RectInt> <>9__58_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RectInt <InitAsync>b__54_0(TempleRaidingItem x) { }

		[NullableContext(0)]
		internal RectInt <NextStage>b__58_0(TempleRaidingItem x) { }

		[NullableContext(0)]
		internal RectInt <OnClose>b__39_0(TempleRaidingItem x) { }

		[NullableContext(0)]
		internal bool <ToNextStage>b__56_0(IBaseWindow x) { }

	}

	[CompilerGenerated]
	private struct <InitAsync>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingWindow <>4__this; //Field offset: 0x18
		private int <stage>5__2; //Field offset: 0x20
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x28
		private int <>7__wrap3; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitAsync>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingWindow <>4__this; //Field offset: 0x20
		public int stage; //Field offset: 0x28
		public bool isInitPersistentData; //Field offset: 0x2C
		[Nullable(0)]
		public string lootPackage; //Field offset: 0x30
		[Nullable(0)]
		public IEnumerable<RectInt> previousItemsField; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <reward>5__2; //Field offset: 0x48
		[Nullable(0)]
		private DataRequestTempleRaidingInitState <request>5__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestTempleRaidingInitState> <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestTempleRaidingReshuffle> <>u__2; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__3; //Field offset: 0x88

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <NextStage>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingWindow <>4__this; //Field offset: 0x20
		public int stage; //Field offset: 0x28
		[Nullable(0)]
		public string lootPackage; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowAdVideoAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<TempleRaidingAdRewardRequest> <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ToNextStage>d__56 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TempleRaidingWindow <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public Tween delayTween; //Field offset: 0x20
		private CancellationToken <cancellationToken>5__2; //Field offset: 0x28
		[Nullable(0)]
		private TempleRaidingDoor <door>5__3; //Field offset: 0x30
		[Nullable(0)]
		private ILootPackage <lootPackage>5__4; //Field offset: 0x38
		[Nullable(0)]
		private Sequence <sequence>5__5; //Field offset: 0x40
		private int <nextStage>5__6; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IDataModelItem> <reward>5__7; //Field offset: 0x50
		[Nullable(0)]
		private IBaseWindow <warningPopUp>5__8; //Field offset: 0x58
		private Awaiter <>u__1; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<TempleRaidingItem> _items; //Field offset: 0x120
	[SerializeField]
	[Space]
	private RectTransform doorContainer; //Field offset: 0x128
	[SerializeField]
	private RectTransform forwardDoorContainer; //Field offset: 0x130
	[SerializeField]
	private TempleRaidingField field; //Field offset: 0x138
	[SerializeField]
	private RectTransform topLayer; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TempleRaidingProgressPanel templeRaidingProgressBar; //Field offset: 0x148
	[SerializeField]
	private ResourceBar resourceBar; //Field offset: 0x150
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x158
	[SerializeField]
	private Image background; //Field offset: 0x160
	[SerializeField]
	private Image currencyIcon; //Field offset: 0x168
	[SerializeField]
	private TempleRaidingTutorial templeRaidingTutorial; //Field offset: 0x170
	[SerializeField]
	[Space]
	private Color completeColor; //Field offset: 0x178
	[SerializeField]
	private CanvasGroup[] completeStates; //Field offset: 0x188
	[SerializeField]
	private GameObject[] completeStateDisableObjects; //Field offset: 0x190
	[SerializeField]
	[Space]
	private RectTransform adButton; //Field offset: 0x198
	[SerializeField]
	private GameObject adIcon; //Field offset: 0x1A0
	[SerializeField]
	private GameObject adTicketIcon; //Field offset: 0x1A8
	[SerializeField]
	private GameObject adEnableState; //Field offset: 0x1B0
	[SerializeField]
	private GameObject adDisableState; //Field offset: 0x1B8
	[SerializeField]
	private CanvasGroup bottomBar; //Field offset: 0x1C0
	[SerializeField]
	private TMP_Text levelProgressText; //Field offset: 0x1C8
	[SerializeField]
	private GameObject levelProgressLabel; //Field offset: 0x1D0
	[SerializeField]
	[Space]
	private Image transitionFade; //Field offset: 0x1D8
	[SerializeField]
	private ShopButton shopButton; //Field offset: 0x1E0
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x1E8
	private IFeatureTimer _featureTimer; //Field offset: 0x1F0
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1F8
	private IFeaturePackage _featurePackage; //Field offset: 0x200
	private IConfigTempleRaiding _config; //Field offset: 0x208
	private IDataModelTempleRaiding _persistentData; //Field offset: 0x210
	[Nullable(2)]
	private IConfigTempleRaidingStage _stageConfig; //Field offset: 0x218
	[Nullable(2)]
	private TempleRaidingDoor _door; //Field offset: 0x220
	[Nullable(2)]
	private IConfigLiveOpsEvent _liveOpsEvent; //Field offset: 0x228
	private UniTask showAdTask; //Field offset: 0x230
	private bool _isInit; //Field offset: 0x240

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TempleRaidingWindow() { }

	private bool CheckNext() { }

	private void FieldOnCollectItem(TempleRaidingItem item) { }

	public virtual WindowType get_WindowType() { }

	private TempleRaidingItem GetClosestItem(Vector2Int position) { }

	public virtual void Hide(bool animated = true) { }

	[AsyncStateMachine(typeof(<InitAsync>d__54))]
	[NullableContext(2)]
	private UniTask<IReadOnlyList`1<IDataModelItem>> InitAsync(int stage, bool isInitPersistentData, CancellationToken cancellationToken, string lootPackage = null, IEnumerable<RectInt> previousItemsField = null) { }

	[AsyncStateMachine(typeof(<InitAsync>d__53))]
	private UniTask InitAsync() { }

	private Vector2Int[] InitItems() { }

	private void InitTutorial() { }

	private bool IsFieldFinish() { }

	[AsyncStateMachine(typeof(<NextStage>d__58))]
	private UniTask<IReadOnlyList`1<IDataModelItem>> NextStage(string lootPackage, int stage) { }

	public void OnAdRewardButtonClick() { }

	public void OnBackClick() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnFindButtonClick() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdateHandler() { }

	private void Reset() { }

	public virtual void ResetElement() { }

	private void SetLevelLabel(int stage) { }

	private void SetPositionItems(IReadOnlyList<IDataModelTempleRaidingItem> items) { }

	private void SetupShop() { }

	public void ShopButtonOnClick() { }

	[AsyncStateMachine(typeof(<ShowAdVideoAsync>d__52))]
	private UniTask ShowAdVideoAsync() { }

	private void ShowCompleteState(float duration) { }

	public void ShowRulesPopUp() { }

	[AsyncStateMachine(typeof(<ToNextStage>d__56))]
	[NullableContext(2)]
	private UniTask ToNextStage(Tween delayTween = null) { }

	private void UpdateAdButtonState() { }

}

