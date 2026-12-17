namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal class UIController : MonoBehaviour, IUI, IModule, IModuleInitialize, IModuleUpdate
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<WindowOrderData> <>9__106_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__121_0; //Field offset: 0x10
		[Nullable(0)]
		public static TweenCallback <>9__167_1; //Field offset: 0x18
		[Nullable(0)]
		public static Message <>9__171_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <CheckQueue>b__106_0(WindowOrderData item) { }

		internal void <OnLoginError>b__121_0() { }

		internal void <ShowNoCardSpacePopup>b__171_0() { }

		internal void <StartHideLoadPanel>b__167_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__85
	{
		[Nullable(0)]
		public static readonly <>c__85<T, T2> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__85_0; //Field offset: 0x0

		private static <>c__85`2() { }

		public <>c__85`2() { }

		[NullableContext(0)]
		internal bool <ChangeGuildState>b__85_0(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Type[] windows; //Field offset: 0x10

		public <>c__DisplayClass101_0() { }

		internal bool <CloseWindowsExcept>b__0(IBaseWindow window) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_1
	{
		[Nullable(0)]
		public Type windowType; //Field offset: 0x10

		public <>c__DisplayClass101_1() { }

		[NullableContext(0)]
		internal bool <CloseWindowsExcept>b__1(Type w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass160_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Func<IBaseWindow> message; //Field offset: 0x10
		public bool isCloseWindow; //Field offset: 0x18
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x20

		public <>c__DisplayClass160_0() { }

		internal void <ShowLoadPanel>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass186_0
	{
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x10
		public LoginSourceType source; //Field offset: 0x18
		[Nullable(0)]
		public AccountUserPanelData currentPanelData; //Field offset: 0x20
		[Nullable(0)]
		public AccountUserPanelData alternativePanelData; //Field offset: 0x28

		public <>c__DisplayClass186_0() { }

		internal bool <ShowAccountSelectionWindow>b__2() { }

		internal void <ShowAccountSelectionWindow>b__3() { }

		internal void <ShowAccountSelectionWindow>g__CancelChange|1(AccountUserPanelData cancel) { }

		internal void <ShowAccountSelectionWindow>g__ConfirmChange|0(AccountUserPanelData selected, AccountUserPanelData rejected) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass187_0
	{
		public LoginSourceType source; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
		public ValueTuple<IAuthProvider, NetworkContext> selected; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
		public ValueTuple<IAuthProvider, NetworkContext> rejected; //Field offset: 0x28
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x38

		public <>c__DisplayClass187_0() { }

		internal void <ShowAccountAlertWindow>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x0
		public bool isWaitForSingle; //Field offset: 0x0

		public <>c__DisplayClass86_0`1() { }

		internal bool <WaitForSingeWindow>b__1() { }

		internal void <WaitForSingeWindow>g__AfterCloseWindowHandler|0(IBaseWindow baseWindow) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x10
		public bool isLoadPanelVisible; //Field offset: 0x18

		public <>c__DisplayClass87_0() { }

		internal bool <LoadScene>b__0() { }

		[NullableContext(2)]
		internal IBaseWindow <LoadScene>b__1() { }

		internal bool <LoadScene>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass88_0
	{
		public bool isWaitForClose; //Field offset: 0x0

		public <>c__DisplayClass88_0`1() { }

		internal bool <WaitForCloseWindow>b__1() { }

		internal void <WaitForCloseWindow>g__AfterCloseWindowHandler|0(IBaseWindow baseWindow) { }

	}

	[CompilerGenerated]
	private struct <HideLoadPanelAsync>d__166 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x20
		public bool isDelay; //Field offset: 0x28
		public float delay; //Field offset: 0x2C
		public bool animated; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadScene>d__87 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private <>c__DisplayClass87_0 <>8__1; //Field offset: 0x20
		[Nullable(0)]
		public string sceneName; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		private AsyncOperationAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowAccountSelectionWindow>d__186 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x18
		public LoginSourceType source; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public ValueTuple<IAuthProvider, NetworkContext> current; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public ValueTuple<IAuthProvider, NetworkContext> alternative; //Field offset: 0x38
		[Nullable(0)]
		public string localizationLabelKey; //Field offset: 0x48
		[Nullable(0)]
		private AccountSelectionWindowData <data>5__2; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForCloseWindow>d__88 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForSingeWindow>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitFrame>d__100 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public WindowOrderData windowOrderData; //Field offset: 0x20
		[Nullable(0)]
		public UIController <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const float Epsilon = 0.0001; //Field offset: 0x0
	private static int _fatalErrorCounter; //Field offset: 0x0
	public const string LocalizationSelectionKey = "AccountSelection"; //Field offset: 0x0
	public const string LocalizationConnectToKey = "ConnectTo"; //Field offset: 0x0
	[Header("Main")]
	[SerializeField]
	private Transform windowsTransform; //Field offset: 0x20
	[SerializeField]
	[Space]
	private ImageTarget antiTapPanel; //Field offset: 0x28
	[SerializeField]
	private GameObject testServerState; //Field offset: 0x30
	private int _antiTapPanelCallCount; //Field offset: 0x38
	[CompilerGenerated]
	private Action UpdateUI; //Field offset: 0x40
	[CompilerGenerated]
	private Action UpdateFrame; //Field offset: 0x48
	[CompilerGenerated]
	private Action LateUpdateFrame; //Field offset: 0x50
	[CompilerGenerated]
	private Action UpdateCamera; //Field offset: 0x58
	[CompilerGenerated]
	private Action UpdateCards; //Field offset: 0x60
	[CompilerGenerated]
	private Action UpdateItems; //Field offset: 0x68
	[CompilerGenerated]
	private Action UpdateResources; //Field offset: 0x70
	[CompilerGenerated]
	private Action ScreenClick; //Field offset: 0x78
	private readonly List<UITimerAction> _timerActions; //Field offset: 0x80
	[CompilerGenerated]
	private bool <PlayAnimations>k__BackingField; //Field offset: 0x88
	private int _waitFramesToUnlockButtons; //Field offset: 0x8C
	private Camera _camera; //Field offset: 0x90
	private readonly List<WindowOrderData> _queuedWindows; //Field offset: 0x98
	private readonly List<IBaseWindow> _openedWindows; //Field offset: 0xA0
	private IFeatureTutorial _featureTutorial; //Field offset: 0xA8
	private IFeatureIAP _featureIAP; //Field offset: 0xB0
	private bool _isSilentClosingOfWindows; //Field offset: 0xB8
	private bool _canSwitchScene; //Field offset: 0xB9
	[CompilerGenerated]
	private Action<IBaseWindow> OnOpenWindow; //Field offset: 0xC0
	[CompilerGenerated]
	private Action<IBaseWindow> OnAfterCloseWindow; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <IsHoldCheckClosePrevious>k__BackingField; //Field offset: 0xD0
	private int _order; //Field offset: 0xD4
	private int _orderOffset; //Field offset: 0xD8
	[Header("Preloader panel")]
	[SerializeField]
	private CanvasGroup preloaderPanel; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text preloaderText; //Field offset: 0xE8
	[SerializeField]
	private PreloaderAnimation preloaderAnim; //Field offset: 0xF0
	private int _countСalls; //Field offset: 0xF8
	private Tween _fadePreloaderTween; //Field offset: 0x100
	[CompilerGenerated]
	private bool <IsPreloaderShowed>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private bool <IsFatalErrorWindowShowed>k__BackingField; //Field offset: 0x109
	[CompilerGenerated]
	private bool <IsLoadingErrorWindowShowed>k__BackingField; //Field offset: 0x10A
	[Header("Loading Panel")]
	[SerializeField]
	private GameObject loadingPanel; //Field offset: 0x110
	[SerializeField]
	private Material loadingPanelMaterial; //Field offset: 0x118
	[SerializeField]
	private CanvasGroup loadingBar; //Field offset: 0x120
	private Tween _loadingPanelTween; //Field offset: 0x128
	private Tween _loadingBarTween; //Field offset: 0x130
	private bool _loadPanelShow; //Field offset: 0x138
	private bool _preloaderLoadingBar; //Field offset: 0x139
	private readonly List<IBaseWindow> _loadWindows; //Field offset: 0x140

	public override event Action LateUpdateFrame
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<IBaseWindow> OnAfterCloseWindow
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IBaseWindow> OnOpenWindow
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action ScreenClick
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateCamera
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateCards
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateFrame
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateItems
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateResources
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action UpdateUI
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override Camera GetCamera
	{
		 get { } //Length: 8
	}

	public override int InQueueCount
	{
		 get { } //Length: 72
	}

	public override bool IsEnabledAntiTapPanel
	{
		 get { } //Length: 16
	}

	private bool IsFatalErrorWindowShowed
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsHoldCheckClosePrevious
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	private bool IsLoadingErrorWindowShowed
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool IsPreloaderShowed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override IReadOnlyList<IBaseWindow> OpenedWindows
	{
		 get { } //Length: 8
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public override bool PlayAnimations
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override IBaseWindow PreLastOpenedWindow
	{
		 get { } //Length: 120
	}

	public UIController() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckQueue>b__106_1(IBaseWindow window) { }

	[CompilerGenerated]
	private void <HidePreloader>g__Action|143_0() { }

	[CompilerGenerated]
	private void <StartHideLoadPanel>g__Action|167_0() { }

	[CompilerGenerated]
	private string <UpdateCurrentWindowStateInAnalytics>g__AllWindowsState|99_0() { }

	[CompilerGenerated]
	public override void add_LateUpdateFrame(Action value) { }

	[CompilerGenerated]
	public override void add_OnAfterCloseWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public override void add_OnOpenWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public override void add_ScreenClick(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateCamera(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateCards(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateFrame(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateItems(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateResources(Action value) { }

	[CompilerGenerated]
	public override void add_UpdateUI(Action value) { }

	public override void AddNeedLoadPanel(IBaseWindow window) { }

	public override void AddWindow(IBaseWindow window) { }

	private void AddWindowToQueue(IBaseWindow window, WindowData windowData, int order, WindowOpenWhen condition, bool noUseTimeScale = false) { }

	public override void BlockButtons() { }

	public override void CardsUpdate() { }

	private void ChangedActiveScene(Scene current, Scene next) { }

	public override T ChangeGuildState(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false) { }

	private void CheckQueue() { }

	public override void ClearAllNeedsLoadPanel() { }

	public override void CloseAllWindows() { }

	[NullableContext(0)]
	public override void CloseWindow(bool animated = true) { }

	[NullableContext(2)]
	public override void CloseWindowsDuplicate() { }

	public override void CloseWindowsExcept(Func<IBaseWindow, Boolean> conditionFunc) { }

	public override void CloseWindowsExcept(Type[] windows) { }

	public override void DisableAntiTapPanel(bool force = false) { }

	public override void EnableAntiTapPanel() { }

	private void FixedUpdate() { }

	public override Camera get_GetCamera() { }

	public override int get_InQueueCount() { }

	public override bool get_IsEnabledAntiTapPanel() { }

	[CompilerGenerated]
	private bool get_IsFatalErrorWindowShowed() { }

	[CompilerGenerated]
	public override bool get_IsHoldCheckClosePrevious() { }

	[CompilerGenerated]
	private bool get_IsLoadingErrorWindowShowed() { }

	[CompilerGenerated]
	public override bool get_IsPreloaderShowed() { }

	public override IReadOnlyList<IBaseWindow> get_OpenedWindows() { }

	public override int get_Order() { }

	[CompilerGenerated]
	public override bool get_PlayAnimations() { }

	public override IBaseWindow get_PreLastOpenedWindow() { }

	private void GetOutQueue(int itemIndex) { }

	[NullableContext(0)]
	public override T GetWindow() { }

	[NullableContext(0)]
	public override T GetWindowFullSreeen() { }

	public override IBaseWindow GetWindowUnderTarget(IBaseWindow window) { }

	public override void HideLoadPanel(bool isDelay = false, float delay = 0.25, bool animated = true) { }

	[AsyncStateMachine(typeof(<HideLoadPanelAsync>d__166))]
	private UniTask HideLoadPanelAsync(bool isDelay, float delay, bool animated, CancellationToken token) { }

	public override void HidePreloader(bool animated = true, bool force = false) { }

	public override bool IsButtonsLocked() { }

	private bool IsDefaultWindow(IBaseWindow window) { }

	public override bool IsNeedLoadPanel(IBaseWindow window) { }

	[NullableContext(0)]
	public override bool IsOpenWindow() { }

	[NullableContext(0)]
	public bool IsOpenWindowSingle() { }

	[NullableContext(0)]
	public override bool IsVisibleWindow() { }

	public override void ItemsUpdate() { }

	private void LateUpdate() { }

	[AsyncStateMachine(typeof(<LoadScene>d__87))]
	public override UniTask LoadScene(string sceneName) { }

	private void OnDataRequestError(IEventBase eventBase) { }

	public void OnDestroy() { }

	private void OnDestroyUtils() { }

	public override void OnInitialize() { }

	private void OnInitializeUtils() { }

	private void OnLoginError(LoginSourceType source, IAuthProvider provider, LoginErrorType errorType) { }

	private void OnNetworkEvent(NetworkEventType eventType, IError error) { }

	private void OnPreloaderHide() { }

	private void OnPreloaderShow() { }

	public override void OnUpdate(float deltaTime) { }

	private void OpeningWindow(WindowOrderData windowOrderData) { }

	private void OpenShop() { }

	public override T OpenWindow(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false, bool resetQueue = false) { }

	public override IBaseWindow OpenWindow(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false, bool resetQueue = false) { }

	public void RedirectNotEnoughGems() { }

	[CompilerGenerated]
	public override void remove_LateUpdateFrame(Action value) { }

	[CompilerGenerated]
	public override void remove_OnAfterCloseWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public override void remove_OnOpenWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public override void remove_ScreenClick(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateCamera(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateCards(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateFrame(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateItems(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateResources(Action value) { }

	[CompilerGenerated]
	public override void remove_UpdateUI(Action value) { }

	public override bool RemoveNeedLoadPanel(IBaseWindow window) { }

	public override void RemoveWindow(IBaseWindow window) { }

	public override void ResetQueue() { }

	public override void ResourcesUpdate() { }

	public override void RiseWindow(IBaseWindow window) { }

	private void SceneUnloaded(Scene current) { }

	[CompilerGenerated]
	private void set_IsFatalErrorWindowShowed(bool value) { }

	[CompilerGenerated]
	public override void set_IsHoldCheckClosePrevious(bool value) { }

	[CompilerGenerated]
	private void set_IsLoadingErrorWindowShowed(bool value) { }

	[CompilerGenerated]
	private void set_IsPreloaderShowed(bool value) { }

	[CompilerGenerated]
	public override void set_PlayAnimations(bool value) { }

	public override void SetCanvasCamera(Canvas canvas) { }

	private void ShowAccountAlertWindow(LoginSourceType source, ValueTuple<IAuthProvider, NetworkContext> selected, ValueTuple<IAuthProvider, NetworkContext> rejected) { }

	public override void ShowAccountSelectionWindow(LoginSourceType type, ValueTuple<IAuthProvider, NetworkContext> current, ValueTuple<IAuthProvider, NetworkContext> alternative) { }

	[AsyncStateMachine(typeof(<ShowAccountSelectionWindow>d__186))]
	private UniTask ShowAccountSelectionWindow(LoginSourceType source, ValueTuple<IAuthProvider, NetworkContext> current, ValueTuple<IAuthProvider, NetworkContext> alternative, string localizationLabelKey) { }

	public override void ShowBanned() { }

	public override void ShowErrorPanel(string text, bool localize, Action onClose = null, float size = 600, bool animated = true) { }

	public override void ShowFatalBundleError() { }

	public override void ShowFatalError(IError error = null) { }

	public void ShowFatalServerRestartError() { }

	public override void ShowInfoWindow(RectTransform mainRect, string label, string body = "", bool localize = true) { }

	public override void ShowInitializationIAPError(string error) { }

	public override void ShowLoadingError(bool isMigrationNotSupport) { }

	public override void ShowLoadPanel(Func<IBaseWindow> message, bool animated = true, bool showLoadingBar = false, bool isCloseWindow = false) { }

	public override void ShowNextInInfo(RectTransform mainRect, string label, TimeSpan timer) { }

	public override void ShowNoCardSpacePopup() { }

	public override void ShowPreloader(bool animated = true) { }

	public override void ShowPreloaderWithText(string text, bool animated = true) { }

	public override void ShowStageServerNotAvailable() { }

	public override void SpawnFly(int count, Vector3 startPosition, FlyPrefab prefab, float flyTimedMult = 1) { }

	private void StartHideLoadPanel(bool isDelay, float delay, bool animated) { }

	public override void TimerAction(Action action, float time, bool realTime = false) { }

	public override void TransitionTooltipForSoftCurrency(string softCurrency) { }

	public override void TransitionTooltipForSoftCurrency(string softCurrency, string labelText, string infoText) { }

	public override void TransitionTooltips(Nullable<ResourceType> resourceType, IConfigCard cardConfig = null, string shopCategory = null) { }

	public override void TransitionTooltips(Nullable<MissionTrigger> missionTrigger) { }

	public override void TransitionTooltips(Nullable<MissionTrigger> missionTrigger, string infoText) { }

	public override void TransitionTooltips(string places, string infoText) { }

	public override void TransitionTooltips(string places, string labelText, string infoText, UnityAction infoCallback) { }

	public override void TransitionTooltipsEquip(string setId) { }

	public override void TransitionTooltipsFragmentSummon(IConfigCard cardConfig, string places, bool isEmptyState = false) { }

	public override void TransitionTooltipsFuse(IConfigCard cardConfig, string places) { }

	public override void TrashUpdateOrders() { }

	private void Update() { }

	private void UpdateCanvasCamera() { }

	private void UpdateCanvasesState() { }

	private void UpdateCurrentWindowStateInAnalytics() { }

	private void UpdateOrders() { }

	[AsyncStateMachine(typeof(<WaitForCloseWindow>d__88`1))]
	[NullableContext(0)]
	public override UniTask WaitForCloseWindow(CancellationToken token) { }

	[AsyncStateMachine(typeof(<WaitForSingeWindow>d__86`1))]
	[NullableContext(0)]
	public override UniTask WaitForSingeWindow(CancellationToken token) { }

	[AsyncStateMachine(typeof(<WaitFrame>d__100))]
	private UniTask WaitFrame(WindowOrderData windowOrderData, CancellationToken token) { }

}

