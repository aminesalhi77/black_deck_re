namespace BlackDeck.UI;

[NullableContext(1)]
public interface IUI : IModule
{

	public event Action LateUpdateFrame
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IBaseWindow> OnAfterCloseWindow
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IBaseWindow> OnOpenWindow
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action ScreenClick
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateCamera
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateCards
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateFrame
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateItems
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateResources
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action UpdateUI
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public Camera GetCamera
	{
		 get { } //Length: 0
	}

	public int InQueueCount
	{
		 get { } //Length: 0
	}

	public bool IsEnabledAntiTapPanel
	{
		 get { } //Length: 0
	}

	public bool IsHoldCheckClosePrevious
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsPreloaderShowed
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBaseWindow> OpenedWindows
	{
		 get { } //Length: 0
	}

	public bool PlayAnimations
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBaseWindow PreLastOpenedWindow
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_LateUpdateFrame(Action value) { }

	[CompilerGenerated]
	public void add_OnAfterCloseWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public void add_OnOpenWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public void add_ScreenClick(Action value) { }

	[CompilerGenerated]
	public void add_UpdateCamera(Action value) { }

	[CompilerGenerated]
	public void add_UpdateCards(Action value) { }

	[CompilerGenerated]
	public void add_UpdateFrame(Action value) { }

	[CompilerGenerated]
	public void add_UpdateItems(Action value) { }

	[CompilerGenerated]
	public void add_UpdateResources(Action value) { }

	[CompilerGenerated]
	public void add_UpdateUI(Action value) { }

	public void AddNeedLoadPanel(IBaseWindow window) { }

	public void AddWindow(IBaseWindow window) { }

	public void BlockButtons() { }

	public void CardsUpdate() { }

	public T ChangeGuildState(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false) { }

	public void ClearAllNeedsLoadPanel() { }

	public void CloseAllWindows() { }

	[NullableContext(0)]
	public void CloseWindow(bool animated = true) { }

	[NullableContext(2)]
	public void CloseWindowsDuplicate() { }

	public void CloseWindowsExcept(Func<IBaseWindow, Boolean> conditionFunc) { }

	public void CloseWindowsExcept(Type[] windows) { }

	public void DisableAntiTapPanel(bool force = false) { }

	public void EnableAntiTapPanel() { }

	public Camera get_GetCamera() { }

	public int get_InQueueCount() { }

	public bool get_IsEnabledAntiTapPanel() { }

	public bool get_IsHoldCheckClosePrevious() { }

	public bool get_IsPreloaderShowed() { }

	public IReadOnlyList<IBaseWindow> get_OpenedWindows() { }

	public bool get_PlayAnimations() { }

	public IBaseWindow get_PreLastOpenedWindow() { }

	public T GetWindow() { }

	public T GetWindowFullSreeen() { }

	public IBaseWindow GetWindowUnderTarget(IBaseWindow window) { }

	public void HideLoadPanel(bool isDelay = true, float delay = 0.25, bool animated = true) { }

	public void HidePreloader(bool animated = true, bool force = false) { }

	public bool IsButtonsLocked() { }

	public bool IsNeedLoadPanel(IBaseWindow window) { }

	[NullableContext(0)]
	public bool IsOpenWindow() { }

	[NullableContext(0)]
	public bool IsVisibleWindow() { }

	public void ItemsUpdate() { }

	public UniTask LoadScene(string sceneName) { }

	public IBaseWindow OpenWindow(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false, bool resetQueue = false) { }

	public T OpenWindow(string poolTag, WindowData data = null, int order = 99, WindowOpenWhen condition = 0, bool noUseTimeScale = false, bool resetQueue = false) { }

	[CompilerGenerated]
	public void remove_LateUpdateFrame(Action value) { }

	[CompilerGenerated]
	public void remove_OnAfterCloseWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public void remove_OnOpenWindow(Action<IBaseWindow> value) { }

	[CompilerGenerated]
	public void remove_ScreenClick(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateCamera(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateCards(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateFrame(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateItems(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateResources(Action value) { }

	[CompilerGenerated]
	public void remove_UpdateUI(Action value) { }

	public bool RemoveNeedLoadPanel(IBaseWindow window) { }

	public void RemoveWindow(IBaseWindow window) { }

	public void ResetQueue() { }

	public void ResourcesUpdate() { }

	public void RiseWindow(IBaseWindow window) { }

	public void set_IsHoldCheckClosePrevious(bool value) { }

	public void set_PlayAnimations(bool value) { }

	public void SetCanvasCamera(Canvas canvas) { }

	public void ShowAccountSelectionWindow(LoginSourceType type, ValueTuple<IAuthProvider, NetworkContext> current, ValueTuple<IAuthProvider, NetworkContext> alternative) { }

	public void ShowBanned() { }

	public void ShowErrorPanel(string text, bool localize, Action onClose = null, float size = 600, bool animated = true) { }

	public void ShowFatalBundleError() { }

	public void ShowFatalError(IError error = null) { }

	public void ShowInfoWindow(RectTransform mainRect, string label, string body = "", bool localize = true) { }

	public void ShowInitializationIAPError(string error) { }

	public void ShowLoadingError(bool isMigrationNotSupport) { }

	public void ShowLoadPanel(Func<IBaseWindow> message, bool animated = true, bool showLoadingBar = false, bool isCloseWindow = false) { }

	public void ShowNextInInfo(RectTransform mainRect, string label, TimeSpan timer) { }

	public void ShowNoCardSpacePopup() { }

	public void ShowPreloader(bool animated = true) { }

	public void ShowPreloaderWithText(string text, bool animated = true) { }

	public void ShowStageServerNotAvailable() { }

	public void SpawnFly(int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult = 1) { }

	public void TimerAction(Action action, float time, bool realTime = false) { }

	public void TransitionTooltipForSoftCurrency(string softCurrency) { }

	public void TransitionTooltipForSoftCurrency(string softCurrency, string labelText, string infoText) { }

	public void TransitionTooltips(Nullable<ResourceType> resourceType, IConfigCard cardConfig = null, string shopCategory = null) { }

	public void TransitionTooltips(string places, string infoText) { }

	public void TransitionTooltips(Nullable<MissionTrigger> missionTrigger, string infoText) { }

	public void TransitionTooltips(Nullable<MissionTrigger> missionTrigger) { }

	public void TransitionTooltips(string places, string labelText, string infoText, UnityAction infoCallback) { }

	public void TransitionTooltipsEquip(string setId) { }

	public void TransitionTooltipsFragmentSummon(IConfigCard cardConfig, string places, bool isEmptyState = false) { }

	public void TransitionTooltipsFuse(IConfigCard cardConfig, string places) { }

	public void TrashUpdateOrders() { }

	[NullableContext(0)]
	public UniTask WaitForCloseWindow(CancellationToken token) { }

	[NullableContext(0)]
	public UniTask WaitForSingeWindow(CancellationToken token) { }

}

