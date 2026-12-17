namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LiveOpsInfoWindow : BaseWindowWithData<LiveOpsWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, String> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GoButtonOnClick>b__49_0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(0)]
		public IBaseWindow openedWindow; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		internal bool <OpenWindow>b__0(IBaseWindow window) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		[Nullable(0)]
		public IBaseWindow openedWindow; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		internal bool <OpenWindow>b__0(IBaseWindow window) { }

	}

	[CompilerGenerated]
	private struct <UpdateLeaderboard>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LiveOpsInfoWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string TooltipsLocalizeKey = "Windows.TransitionTooltips.EventPoints.Info"; //Field offset: 0x0
	private const string EVENT_POINT_KEY = "<size=140%><sprite name={0}></size> {1}/{2}"; //Field offset: 0x0
	private const string LocalizeKey = "Windows.Event."; //Field offset: 0x0
	[Header("Header Components")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x128
	[Header("Main Panel Components")]
	[SerializeField]
	private TMP_Text label1Text; //Field offset: 0x130
	[SerializeField]
	private TMP_Text label2Text; //Field offset: 0x138
	[SerializeField]
	[Space]
	private DownloadImage titleImage; //Field offset: 0x140
	[SerializeField]
	[Space]
	private CanvasGroup finishedPanelCanvasGroup; //Field offset: 0x148
	[SerializeField]
	private GameObject finishedTextPanel; //Field offset: 0x150
	[SerializeField]
	private GameObject playerPanel; //Field offset: 0x158
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x160
	[SerializeField]
	private LiveOpsProgressPanel liveOpsProgressPanel; //Field offset: 0x168
	[SerializeField]
	private LiveOpsLeaderboardPanel liveOpsLeaderboardPanel; //Field offset: 0x170
	[SerializeField]
	private LiveOpsRulesPanel liveOpsRulesPanel; //Field offset: 0x178
	[SerializeField]
	[Space]
	private CanvasGroup usersCountCanvasGroup; //Field offset: 0x180
	[SerializeField]
	private TMP_Text usersCountText; //Field offset: 0x188
	[Header("Rules Components")]
	[SerializeField]
	private EffectScroll rulesScroll; //Field offset: 0x190
	[SerializeField]
	private RectTransform rulesScrollRect; //Field offset: 0x198
	[SerializeField]
	private RectTransform infoPanelRect; //Field offset: 0x1A0
	[SerializeField]
	private TMP_Text headerText; //Field offset: 0x1A8
	[SerializeField]
	private TMP_Text liveOpsPointsCountText; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x1B8
	[SerializeField]
	private TMP_Text rulesInfoText; //Field offset: 0x1C0
	[SerializeField]
	private GameObject infoPanel; //Field offset: 0x1C8
	[SerializeField]
	private GameObject lineImage; //Field offset: 0x1D0
	[SerializeField]
	private GameObject leaderboardRewardsState; //Field offset: 0x1D8
	[SerializeField]
	private LiveOpsLeaderboardRewards leaderboardRewards; //Field offset: 0x1E0
	[Header("Buttons")]
	[SerializeField]
	private GameObject openRulesButton; //Field offset: 0x1E8
	[SerializeField]
	private GameObject goTournamentButton; //Field offset: 0x1F0
	[SerializeField]
	private GameObject goEventButton; //Field offset: 0x1F8
	[SerializeField]
	private ShopButton shopTournamentButton; //Field offset: 0x200
	[SerializeField]
	private ShopButton shopEventButton; //Field offset: 0x208
	private string _id; //Field offset: 0x210
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x218
	private IFeatureTimer _featureTimer; //Field offset: 0x220
	private IFeatureResources _featureResources; //Field offset: 0x228
	private IFeaturePlayer _featurePlayer; //Field offset: 0x230
	private IConfigLiveOpsEvent _eventConfig; //Field offset: 0x238
	private LiveOpsEventType _eventType; //Field offset: 0x240
	private LiveOpsStatus _status; //Field offset: 0x244
	private string _liveOpsPointsIconId; //Field offset: 0x248

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LiveOpsInfoWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void GoButtonOnClick() { }

	public virtual void OnCreate() { }

	private void OnLiveOpsStatusChanged(string id) { }

	protected virtual void OnOpen() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnUpdateInfo() { }

	public void OpenRulesButtonOnClick() { }

	private void OpenWindow(string windowPoolTag, WindowData windowData) { }

	private void OpenWindow(string windowPoolTag) { }

	protected virtual void ResetWindow() { }

	private void SetupInfoText() { }

	private void SetupShopButton(ShopButton shopButton) { }

	public void ShopButtonOnClick() { }

	private void UpdateInfo(bool isScroll) { }

	[AsyncStateMachine(typeof(<UpdateLeaderboard>d__59))]
	private UniTask UpdateLeaderboard(CancellationToken token) { }

	private void UpdateTimer() { }

	private void UpdateTournamentEventInfo() { }

}

