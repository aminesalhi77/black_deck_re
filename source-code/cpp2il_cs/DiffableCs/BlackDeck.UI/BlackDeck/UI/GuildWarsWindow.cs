namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarsWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__70_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__71_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__72_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<GuildWarDay, Boolean> <>9__74_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<WarTab, Boolean> <>9__74_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <TriggerCurrentWarOpen>b__71_0(IBaseWindow w) { }

		[NullableContext(0)]
		internal bool <TriggerOpen>b__70_0(IBaseWindow w) { }

		[NullableContext(0)]
		internal bool <TriggerWarChanged>b__72_0(IBaseWindow w) { }

		[NullableContext(0)]
		internal bool <UpdateInfo>b__74_0(GuildWarDay w) { }

		[NullableContext(0)]
		internal bool <UpdateInfo>b__74_1(WarTab t) { }

	}

	[CompilerGenerated]
	private struct <ResetWindowAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildWarsWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float MaxNotificationScaleX = 1; //Field offset: 0x0
	private const float NotificationAnimTime = 0.1; //Field offset: 0x0
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundMyImage; //Field offset: 0x120
	[SerializeField]
	private DownloadImage backgroundEnemyImage; //Field offset: 0x128
	[SerializeField]
	private GuildIcon guildIcon; //Field offset: 0x130
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x138
	[SerializeField]
	private GameObject prevWeekState; //Field offset: 0x140
	[SerializeField]
	private GameObject enemyBgState; //Field offset: 0x148
	[SerializeField]
	private GameObject leagueDefaultIconState; //Field offset: 0x150
	[SerializeField]
	private GameObject leagueIconState; //Field offset: 0x158
	[SerializeField]
	private GameObject leagueChangedState; //Field offset: 0x160
	[SerializeField]
	private GameObject leagueUpState; //Field offset: 0x168
	[SerializeField]
	private GameObject leagueDownState; //Field offset: 0x170
	[SerializeField]
	private GameObject leagueStayState; //Field offset: 0x178
	[SerializeField]
	private GameObject highlightState; //Field offset: 0x180
	[SerializeField]
	private GameObject notificationState; //Field offset: 0x188
	[SerializeField]
	private Image vignette; //Field offset: 0x190
	[SerializeField]
	private DownloadImage leagueIcon; //Field offset: 0x198
	[SerializeField]
	private RectTransform myBgTransform; //Field offset: 0x1A0
	[SerializeField]
	private RectTransform enemyBgTransform; //Field offset: 0x1A8
	[SerializeField]
	private RectTransform enemyBgTargetTransform; //Field offset: 0x1B0
	[SerializeField]
	private RectTransform weekTransform; //Field offset: 0x1B8
	[SerializeField]
	private RectTransform notificationTransform; //Field offset: 0x1C0
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x1C8
	[SerializeField]
	private HorizontalScrollSnap scrollSnap; //Field offset: 0x1D0
	[SerializeField]
	private TabsPanel weekTabsPanel; //Field offset: 0x1D8
	[SerializeField]
	private TabsPanel prevWeekTabsPanel; //Field offset: 0x1E0
	[SerializeField]
	private List<WarTab> weekTabs; //Field offset: 0x1E8
	[SerializeField]
	private List<WarTab> prevWeekTabs; //Field offset: 0x1F0
	[SerializeField]
	private GuildWarNoBattleState noBattleState; //Field offset: 0x1F8
	[SerializeField]
	private GuildWarWeekState weekState; //Field offset: 0x200
	[SerializeField]
	private GuildWarBattleState battleState; //Field offset: 0x208
	[SerializeField]
	private GuildWarBattleLogState battleLogState; //Field offset: 0x210
	[SerializeField]
	private Color vignetteMyColor; //Field offset: 0x218
	[SerializeField]
	private Color vignetteCenterColor; //Field offset: 0x228
	[SerializeField]
	private Color vignetteEnemyColor; //Field offset: 0x238
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x248
	private IFeatureGuilds _featureGuilds; //Field offset: 0x250
	private IFeatureTimer _featureTimer; //Field offset: 0x258
	private IFeatureTutorial _featureTutorial; //Field offset: 0x260
	private IReadOnlyList<GuildWarDay> _week; //Field offset: 0x268
	private IReadOnlyList<GuildWarDay> _prevWeek; //Field offset: 0x270
	private bool _isPrevWeekState; //Field offset: 0x278
	private List<GuildWarBaseState> _states; //Field offset: 0x280
	private bool _isEnemyBgState; //Field offset: 0x288
	private RectTransform _enemyBgTarget; //Field offset: 0x290
	private bool _isPreviousActive; //Field offset: 0x298
	private int _currentIndex; //Field offset: 0x29C
	private DateTime _currentMonday; //Field offset: 0x2A0
	private Tween _notificationAnimation; //Field offset: 0x2A8
	private float _targetNotificationScaleX; //Field offset: 0x2B0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarsWindow() { }

	protected virtual void AfterClose() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAfterCloseWindow(IBaseWindow baseWindow) { }

	public virtual void OnCreate() { }

	private void OnDailyRewardsChanged() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildTap() { }

	private void OnGuildWarsChanged() { }

	public void OnInfoButtonTap() { }

	public void OnLeaderboardTap() { }

	public void OnNextWarDefenseTap() { }

	protected virtual void OnOpen() { }

	public void OnPreviousWeekTabTap(int index) { }

	private void OnScrollChangeEnd(int arg0) { }

	private void OnScrollChangeStart() { }

	public virtual void OnVisible() { }

	public void OnWeekTabTap(int index) { }

	public void OpenGuildChatOnClick() { }

	private void RefreshGuild(NetworkGuildInfo guildInfo) { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ResetWindowAsync>d__76))]
	private UniTask ResetWindowAsync(CancellationToken token) { }

	private void SelectTab(List<WarTab> tabs, int index) { }

	private void SetActiveState(WarTab warTab) { }

	private void SetActiveState(GuildWarBaseState activeState, WarTab warTab) { }

	private void SetEnemyBgState(bool isEnemyBgState, RectTransform target = null, float progress = 0.5) { }

	private void Setup() { }

	private void TriggerCurrentWarOpen() { }

	private void TriggerOpen() { }

	private void TriggerWarChanged() { }

	private void Update() { }

	private void UpdateInfo() { }

	private void UpdateLeagueInfo() { }

	private void UpdateUsersOnline(int onlineAmount) { }

}

