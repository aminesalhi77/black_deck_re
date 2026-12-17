using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace BlackDeck.UI;

internal class UIController : MonoBehaviour, IUI, IModule, IModuleInitialize, IModuleUpdate
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass87_0
	{
		public UIController _003C_003E4__this;

		public bool isLoadPanelVisible;

		internal bool _003CLoadScene_003Eb__0()
		{
			return false;
		}

		internal IBaseWindow? _003CLoadScene_003Eb__1()
		{
			return null;
		}

		internal bool _003CLoadScene_003Eb__2()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHideLoadPanelAsync_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public UIController _003C_003E4__this;

		public bool isDelay;

		public float delay;

		public bool animated;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadScene_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIController _003C_003E4__this;

		private _003C_003Ec__DisplayClass87_0 _003C_003E8__1;

		public string sceneName;

		private UniTask.Awaiter _003C_003Eu__1;

		private UnityAsyncExtensions.AsyncOperationAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowAccountSelectionWindow_003Ed__186 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIController _003C_003E4__this;

		public ConfigEnums.LoginSourceType source;

		public (IAuthProvider, NetworkContext) current;

		public (IAuthProvider, NetworkContext) alternative;

		public string localizationLabelKey;

		private AccountSelectionWindowData _003Cdata_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitForCloseWindow_003Ed__88<T> : IAsyncStateMachine where T : notnull, IBaseWindow
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitForSingeWindow_003Ed__86<T> : IAsyncStateMachine where T : notnull, IBaseWindow
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIController _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitFrame_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public WindowOrderData windowOrderData;

		public UIController _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public const float Epsilon = 0.0001f;

	[SerializeField]
	[Header("Main")]
	private Transform windowsTransform;

	[Space]
	[SerializeField]
	private ImageTarget antiTapPanel;

	[SerializeField]
	private GameObject testServerState;

	private int _antiTapPanelCallCount;

	[CompilerGenerated]
	private Action m_UpdateUI;

	[CompilerGenerated]
	private Action m_UpdateFrame;

	[CompilerGenerated]
	private Action m_LateUpdateFrame;

	[CompilerGenerated]
	private Action m_UpdateCamera;

	[CompilerGenerated]
	private Action m_UpdateCards;

	[CompilerGenerated]
	private Action m_UpdateItems;

	[CompilerGenerated]
	private Action m_UpdateResources;

	[CompilerGenerated]
	private Action m_ScreenClick;

	private readonly List<UITimerAction> _timerActions;

	private int _waitFramesToUnlockButtons;

	private Camera _camera;

	private readonly List<WindowOrderData> _queuedWindows;

	private readonly List<IBaseWindow> _openedWindows;

	private IFeatureTutorial _featureTutorial;

	private IFeatureIAP _featureIAP;

	private bool _isSilentClosingOfWindows;

	private bool _canSwitchScene;

	[CompilerGenerated]
	private Action<IBaseWindow> m_OnOpenWindow;

	[CompilerGenerated]
	private Action<IBaseWindow> m_OnAfterCloseWindow;

	private int _order;

	private int _orderOffset;

	private static int _fatalErrorCounter;

	[Header("Preloader panel")]
	[SerializeField]
	private CanvasGroup preloaderPanel;

	[SerializeField]
	private TMP_Text preloaderText;

	[SerializeField]
	private PreloaderAnimation preloaderAnim;

	private int _countСalls;

	private Tween _fadePreloaderTween;

	[Header("Loading Panel")]
	[SerializeField]
	private GameObject loadingPanel;

	[SerializeField]
	private Material loadingPanelMaterial;

	[SerializeField]
	private CanvasGroup loadingBar;

	private Tween _loadingPanelTween;

	private Tween _loadingBarTween;

	private bool _loadPanelShow;

	private bool _preloaderLoadingBar;

	private readonly List<IBaseWindow> _loadWindows;

	public const string LocalizationSelectionKey = "AccountSelection";

	public const string LocalizationConnectToKey = "ConnectTo";

	public bool PlayAnimations { get; set; }

	public bool IsEnabledAntiTapPanel => false;

	public int Order => 0;

	public Camera GetCamera => null;

	public int InQueueCount => 0;

	public IBaseWindow PreLastOpenedWindow => null;

	public IReadOnlyList<IBaseWindow> OpenedWindows => null;

	public bool IsHoldCheckClosePrevious { get; set; }

	public bool IsPreloaderShowed { get; private set; }

	private bool IsFatalErrorWindowShowed { get; set; }

	private bool IsLoadingErrorWindowShowed { get; set; }

	public event Action UpdateUI
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action UpdateFrame
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action LateUpdateFrame
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action UpdateCamera
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action UpdateCards
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action UpdateItems
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action UpdateResources
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action ScreenClick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<IBaseWindow> OnOpenWindow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<IBaseWindow> OnAfterCloseWindow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void OnInitialize()
	{
	}

	public void SpawnFly(int count, Vector3 startPosition, FlyPrefab prefab, float flyTimedMult = 1f)
	{
	}

	public void OnDestroy()
	{
	}

	public void BlockButtons()
	{
	}

	public bool IsButtonsLocked()
	{
		return false;
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void FixedUpdate()
	{
	}

	private void ChangedActiveScene(Scene current, Scene next)
	{
	}

	private void SceneUnloaded(Scene current)
	{
	}

	public void CardsUpdate()
	{
	}

	public void ItemsUpdate()
	{
	}

	public void ResourcesUpdate()
	{
	}

	public void TimerAction(Action action, float time, bool realTime = false)
	{
	}

	public void EnableAntiTapPanel()
	{
	}

	public void DisableAntiTapPanel(bool force = false)
	{
	}

	private void UpdateCanvasCamera()
	{
	}

	public void SetCanvasCamera(Canvas canvas)
	{
	}

	public IBaseWindow OpenWindow(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false)
	{
		return null;
	}

	public T OpenWindow<T>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false) where T : notnull, IBaseWindow
	{
		return default;
	}

	public void CloseWindow<T>(bool animated = true) where T : IBaseWindow
	{
	}

	public T ChangeGuildState<T, T2>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false) where T : notnull, IBaseWindow where T2 : notnull, IBaseWindow
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForSingeWindow_003Ed__86<>))]
	public UniTask WaitForSingeWindow<T>(CancellationToken token) where T : IBaseWindow
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadScene_003Ed__87))]
	public UniTask LoadScene(string sceneName)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForCloseWindow_003Ed__88<>))]
	public UniTask WaitForCloseWindow<T>(CancellationToken token) where T : IBaseWindow
	{
		return default;
	}

	public T GetWindow<T>() where T : IBaseWindow
	{
		return default;
	}

	public T GetWindowFullSreeen<T>() where T : IBaseWindow
	{
		return default;
	}

	public void RiseWindow(IBaseWindow window)
	{
	}

	public IBaseWindow GetWindowUnderTarget(IBaseWindow window)
	{
		return null;
	}

	public bool IsOpenWindow<T>() where T : IBaseWindow
	{
		return false;
	}

	public bool IsVisibleWindow<T>() where T : IBaseWindow
	{
		return false;
	}

	public bool IsOpenWindowSingle<T>() where T : IBaseWindow
	{
		return false;
	}

	public void AddWindow(IBaseWindow window)
	{
	}

	public void RemoveWindow(IBaseWindow window)
	{
	}

	private void OpeningWindow(WindowOrderData windowOrderData)
	{
	}

	private void UpdateCurrentWindowStateInAnalytics()
	{
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__100))]
	private UniTask WaitFrame(WindowOrderData windowOrderData, CancellationToken token)
	{
		return default;
	}

	public void CloseWindowsExcept(params Type[] windows)
	{
	}

	public void CloseWindowsExcept(Func<IBaseWindow, bool> conditionFunc)
	{
	}

	public void CloseWindowsDuplicate<T>()
	{
	}

	public void CloseAllWindows()
	{
	}

	public void ResetQueue()
	{
	}

	private void CheckQueue()
	{
	}

	private void AddWindowToQueue(IBaseWindow window, WindowData windowData, int order, ConfigEnums.WindowOpenWhen condition, bool noUseTimeScale = false)
	{
	}

	private void GetOutQueue(int itemIndex)
	{
	}

	private bool IsDefaultWindow(IBaseWindow window)
	{
		return false;
	}

	private void UpdateCanvasesState()
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void TrashUpdateOrders()
	{
	}

	private void UpdateOrders()
	{
	}

	private void OnInitializeUtils()
	{
	}

	private void OnPreloaderHide()
	{
	}

	private void OnPreloaderShow()
	{
	}

	private void OnDestroyUtils()
	{
	}

	private void OnLoginError(ConfigEnums.LoginSourceType source, IAuthProvider provider, ConfigEnums.LoginErrorType errorType)
	{
	}

	private void OnNetworkEvent(NetworkEventType eventType, IError error)
	{
	}

	private void OnDataRequestError(IEventBase eventBase)
	{
	}

	public void ShowPreloader(bool animated = true)
	{
	}

	public void ShowPreloaderWithText(string text, bool animated = true)
	{
	}

	public void HidePreloader(bool animated = true, bool force = false)
	{
	}

	public void ShowErrorPanel(string text, bool localize, Action onClose = null, float size = 600f, bool animated = true)
	{
	}

	public void ShowLoadingError(bool isMigrationNotSupport)
	{
	}

	public void ShowFatalBundleError()
	{
	}

	public void ShowFatalError(IError error = null)
	{
	}

	public void ShowStageServerNotAvailable()
	{
	}

	public void ShowBanned()
	{
	}

	public void ShowInitializationIAPError(string error)
	{
	}

	public void ShowFatalServerRestartError()
	{
	}

	public void ShowLoadPanel(Func<IBaseWindow?> message, bool animated = true, bool showLoadingBar = false, bool isCloseWindow = false)
	{
	}

	public bool IsNeedLoadPanel(IBaseWindow window)
	{
		return false;
	}

	public void AddNeedLoadPanel(IBaseWindow window)
	{
	}

	public bool RemoveNeedLoadPanel(IBaseWindow window)
	{
		return false;
	}

	public void ClearAllNeedsLoadPanel()
	{
	}

	public void HideLoadPanel(bool isDelay = false, float delay = 0.25f, bool animated = true)
	{
	}

	[AsyncStateMachine(typeof(_003CHideLoadPanelAsync_003Ed__166))]
	private UniTask HideLoadPanelAsync(bool isDelay, float delay, bool animated, CancellationToken token)
	{
		return default;
	}

	private void StartHideLoadPanel(bool isDelay, float delay, bool animated)
	{
	}

	public void ShowInfoWindow(RectTransform mainRect, string label, string body = "", bool localize = true)
	{
	}

	public void ShowNextInInfo(RectTransform mainRect, string label, TimeSpan timer)
	{
	}

	public void RedirectNotEnoughGems()
	{
	}

	public void ShowNoCardSpacePopup()
	{
	}

	private void OpenShop()
	{
	}

	public void TransitionTooltips(ConfigEnums.ResourceType? resourceType, IConfigCard cardConfig = null, string shopCategory = null)
	{
	}

	public void TransitionTooltipForSoftCurrency(string softCurrency)
	{
	}

	public void TransitionTooltipForSoftCurrency(string softCurrency, string labelText, string infoText)
	{
	}

	public void TransitionTooltips(MissionTrigger? missionTrigger)
	{
	}

	public void TransitionTooltips(MissionTrigger? missionTrigger, string infoText)
	{
	}

	public void TransitionTooltips(string places, string infoText)
	{
	}

	public void TransitionTooltips(string places, string labelText, string infoText, UnityAction infoCallback)
	{
	}

	public void TransitionTooltipsEquip(string setId)
	{
	}

	public void TransitionTooltipsFragmentSummon(IConfigCard cardConfig, string places, bool isEmptyState = false)
	{
	}

	public void TransitionTooltipsFuse(IConfigCard cardConfig, string places)
	{
	}

	public void ShowAccountSelectionWindow(ConfigEnums.LoginSourceType type, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative)
	{
	}

	[AsyncStateMachine(typeof(_003CShowAccountSelectionWindow_003Ed__186))]
	private UniTask ShowAccountSelectionWindow(ConfigEnums.LoginSourceType source, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative, string localizationLabelKey)
	{
		return default;
	}

	private void ShowAccountAlertWindow(ConfigEnums.LoginSourceType source, (IAuthProvider provider, NetworkContext context) selected, (IAuthProvider provider, NetworkContext context) rejected)
	{
	}
}
