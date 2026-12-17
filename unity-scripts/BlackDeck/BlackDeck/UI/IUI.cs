using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace BlackDeck.UI;

public interface IUI : IModule
{
	Camera GetCamera { get; }

	bool PlayAnimations { get; set; }

	int InQueueCount { get; }

	IBaseWindow PreLastOpenedWindow { get; }

	IReadOnlyList<IBaseWindow> OpenedWindows { get; }

	bool IsHoldCheckClosePrevious { get; set; }

	bool IsEnabledAntiTapPanel { get; }

	bool IsPreloaderShowed { get; }

	event Action UpdateUI;

	event Action UpdateFrame;

	event Action LateUpdateFrame;

	event Action UpdateCamera;

	event Action UpdateCards;

	event Action UpdateItems;

	event Action UpdateResources;

	event Action ScreenClick;

	event Action<IBaseWindow> OnOpenWindow;

	event Action<IBaseWindow> OnAfterCloseWindow;

	void BlockButtons();

	bool IsButtonsLocked();

	void CardsUpdate();

	void ItemsUpdate();

	void ResourcesUpdate();

	void TimerAction(Action action, float time, bool realTime = false);

	void SetCanvasCamera(Canvas canvas);

	IBaseWindow OpenWindow(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false);

	T OpenWindow<T>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false) where T : notnull, IBaseWindow;

	void CloseWindow<T>(bool animated = true) where T : IBaseWindow;

	T ChangeGuildState<T, T2>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false) where T : notnull, IBaseWindow where T2 : notnull, IBaseWindow;

	UniTask WaitForCloseWindow<T>(CancellationToken token) where T : IBaseWindow;

	UniTask WaitForSingeWindow<T>(CancellationToken token) where T : IBaseWindow;

	UniTask LoadScene(string sceneName);

	T GetWindow<T>() where T : notnull, IBaseWindow;

	T GetWindowFullSreeen<T>() where T : notnull, IBaseWindow;

	void RiseWindow(IBaseWindow window);

	IBaseWindow GetWindowUnderTarget(IBaseWindow window);

	bool IsOpenWindow<T>() where T : IBaseWindow;

	bool IsVisibleWindow<T>() where T : IBaseWindow;

	void AddWindow(IBaseWindow window);

	void RemoveWindow(IBaseWindow window);

	void CloseWindowsExcept(params Type[] windows);

	void CloseWindowsExcept(Func<IBaseWindow, bool> conditionFunc);

	void CloseWindowsDuplicate<T>();

	void CloseAllWindows();

	void ResetQueue();

	void EnableAntiTapPanel();

	void DisableAntiTapPanel(bool force = false);

	void TrashUpdateOrders();

	void ShowPreloader(bool animated = true);

	void ShowPreloaderWithText(string text, bool animated = true);

	void HidePreloader(bool animated = true, bool force = false);

	void ShowErrorPanel(string text, bool localize, Action onClose = null, float size = 600f, bool animated = true);

	void ShowLoadPanel(Func<IBaseWindow?> message, bool animated = true, bool showLoadingBar = false, bool isCloseWindow = false);

	void ShowLoadingError(bool isMigrationNotSupport);

	bool IsNeedLoadPanel(IBaseWindow window);

	void AddNeedLoadPanel(IBaseWindow window);

	bool RemoveNeedLoadPanel(IBaseWindow window);

	void ClearAllNeedsLoadPanel();

	void HideLoadPanel(bool isDelay = true, float delay = 0.25f, bool animated = true);

	void ShowNoCardSpacePopup();

	void ShowInfoWindow(RectTransform mainRect, string label, string body = "", bool localize = true);

	void ShowNextInInfo(RectTransform mainRect, string label, TimeSpan timer);

	void TransitionTooltips(ConfigEnums.ResourceType? resourceType, IConfigCard cardConfig = null, string shopCategory = null);

	void TransitionTooltipForSoftCurrency(string softCurrency);

	void TransitionTooltipForSoftCurrency(string softCurrency, string labelText, string infoText);

	void TransitionTooltips(MissionTrigger? missionTrigger);

	void TransitionTooltips(MissionTrigger? missionTrigger, string infoText);

	void TransitionTooltips(string places, string infoText);

	void TransitionTooltips(string places, string labelText, string infoText, UnityAction infoCallback);

	void TransitionTooltipsEquip(string setId);

	void TransitionTooltipsFragmentSummon(IConfigCard cardConfig, string places, bool isEmptyState = false);

	void TransitionTooltipsFuse(IConfigCard cardConfig, string places);

	void ShowAccountSelectionWindow(ConfigEnums.LoginSourceType type, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative);

	void SpawnFly(int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult = 1f);

	void ShowFatalBundleError();

	void ShowFatalError(IError error = null);

	void ShowStageServerNotAvailable();

	void ShowInitializationIAPError(string error);

	void ShowBanned();
}
