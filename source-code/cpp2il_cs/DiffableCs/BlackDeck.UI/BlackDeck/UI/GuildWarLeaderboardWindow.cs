namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLeaderboardWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarLeaderboard, Int32> <>9__48_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <SetupPanels>b__48_1(NetworkGuildWarLeaderboard l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public GuildWarLeague league; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal bool <SetupPanels>b__0(NetworkGuildWarLeaderboard l) { }

	}

	[CompilerGenerated]
	private struct <UpdateLeaderboardAsync>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarLeaderboardWindow <>4__this; //Field offset: 0x18
		public bool isCurrentWeek; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private NetworkGuildWarMetadataLeaderboard <guildLeague>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<IReadOnlyList<NetworkGuildWarLeaderboard>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GuildIcon guildTopIcon; //Field offset: 0x128
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private SwapStateButton lastWeekButton; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton currentWeekButton; //Field offset: 0x140
	[SerializeField]
	[Space]
	private ScrollRect scrollLastWeek; //Field offset: 0x148
	[SerializeField]
	private ScrollRect scrollCurrentWeek; //Field offset: 0x150
	[SerializeField]
	[Space]
	private TMP_Text guildPositionText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text guildShardText; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GuildIcon guildBottomIcon; //Field offset: 0x168
	[SerializeField]
	private TMP_Text guildNameText; //Field offset: 0x170
	[SerializeField]
	private TMP_Text guildPowerText; //Field offset: 0x178
	[SerializeField]
	[Space]
	private DownloadImage guildLeagueImage; //Field offset: 0x180
	[SerializeField]
	private TMP_Text guildScoreText; //Field offset: 0x188
	[SerializeField]
	[Space]
	private RectTransform guildScorePanelRect; //Field offset: 0x190
	[SerializeField]
	private RectTransform guildPowerPanelRect; //Field offset: 0x198
	[SerializeField]
	private RectTransform guildShardPanelRect; //Field offset: 0x1A0
	[SerializeField]
	private int nameTextMaxSymbols; //Field offset: 0x1A8
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x1B0
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1B8
	private readonly List<GuildWarLeaderboardPanel> _lastWeekPanels; //Field offset: 0x1C0
	private readonly List<GuildWarLeaderboardPanel> _currentWeekPanels; //Field offset: 0x1C8
	private readonly string InfoLocKey; //Field offset: 0x1D0
	private readonly string WindowsLocKey; //Field offset: 0x1D8
	private readonly string _positionFormat; //Field offset: 0x1E0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarLeaderboardWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnCurrentWeekTap() { }

	public void OnDeckpowerPanelClick() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildTap() { }

	public void OnInfoButtonTap() { }

	public void OnLastWeekTap() { }

	public void OnLeagueTap() { }

	protected virtual void OnOpen() { }

	public void OnScorePanelClick() { }

	public void OnShardTap() { }

	private void RefreshLeagueInfo(NetworkGuildWarMetadataLeaderboard guildLeague) { }

	private void RefreshTabState(bool isCurrentWeek) { }

	protected virtual void ResetWindow() { }

	private void SetupPanels(IReadOnlyList<NetworkGuildWarLeaderboard> leaderboard, List<GuildWarLeaderboardPanel> panels, ScrollRect scrollRect, bool isCurrentWeek) { }

	private void ShowLastWeekInfoPopUp() { }

	private void UpdateGuildInfo() { }

	[AsyncStateMachine(typeof(<UpdateLeaderboardAsync>d__42))]
	private UniTask UpdateLeaderboardAsync(bool isCurrentWeek, CancellationToken token) { }

	private void UpdateUsersOnline(int onlineAmount) { }

}

