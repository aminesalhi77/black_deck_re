namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildLobbyWindow : BaseWindowWithData<GuildLobbyWindowData>, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBaseWindow, Boolean> <>9__52_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <RoleChanged>b__52_0(IBaseWindow w) { }

	}

	[CompilerGenerated]
	private struct <OpenGodsAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildLobbyWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private DownloadImage isleImage; //Field offset: 0x128
	[SerializeField]
	private RectTransform godsPreviewInfoButton; //Field offset: 0x130
	[SerializeField]
	[Space]
	private TMP_Text nameText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text membersText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text powerText; //Field offset: 0x150
	[SerializeField]
	[Space]
	private MainMenuOffersList offersList; //Field offset: 0x158
	[SerializeField]
	private GuildIcon guildIcon; //Field offset: 0x160
	[SerializeField]
	private GuildBossPanel guildBossPanel; //Field offset: 0x168
	[SerializeField]
	private GuildWarLobbyPanel guildWarLobbyPanel; //Field offset: 0x170
	[SerializeField]
	private RectTransform guildWarsRectTransform; //Field offset: 0x178
	[SerializeField]
	[Space]
	private Castle castle; //Field offset: 0x180
	[SerializeField]
	private GameObject testFightButtonState; //Field offset: 0x188
	[SerializeField]
	[Space]
	private ChatMessagePanel guildChatMessagePanel; //Field offset: 0x190
	[SerializeField]
	private int nameTextMaxSymbols; //Field offset: 0x198
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1A0
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x1A8
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x1B0
	private IFeaturePlayer _featurePlayer; //Field offset: 0x1B8
	private IFeatureApplication _featureApplication; //Field offset: 0x1C0
	private IFeatureBattle _featureBattle; //Field offset: 0x1C8
	private IFeatureAlerts _featureAlerts; //Field offset: 0x1D0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1D8
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x1E0
	private IFeatureOffers _featureOffers; //Field offset: 0x1E8
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x1F0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildLobbyWindow() { }

	[CompilerGenerated]
	private void <OnJoinLeaveGuild>b__57_0() { }

	[CompilerGenerated]
	internal static void <OnPlayerIsBannedChanged>g__Action|60_0() { }

	protected virtual void AfterClose() { }

	private void CheckGuildDailyQuest() { }

	private bool CheckGuildLevelUp() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnGodsPreviewInfoTap() { }

	private void OnGuildBossesStateChanged() { }

	public void OnGuildBossTap() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildQuestsTap() { }

	public void OnGuildShopTap() { }

	public void OnGuildWarGodsSummonTap() { }

	private void OnGuildWarsChanged() { }

	public void OnGuildWarsTap() { }

	private void OnJoinLeaveGuild() { }

	protected virtual void OnOpen() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnRoleChanged(bool isPromoted) { }

	public void OnTestFightTap() { }

	public virtual void OnVisible() { }

	[AsyncStateMachine(typeof(<OpenGodsAsync>d__63))]
	private UniTask OpenGodsAsync(CancellationToken token) { }

	public void OpenGodsOnClick() { }

	public void OpenGuildChatOnClick() { }

	public void OpenGuildFeaturesInfoOnClick() { }

	public void OpenGuildInfoOnClick() { }

	protected virtual void ResetWindow() { }

	private bool RoleChanged(bool isPromoted) { }

	private void SetupCastle() { }

	private void ShowOffers() { }

	private IBaseWindow TestFight() { }

	private bool TriggerOpen() { }

	private void UpdateGuildBoss() { }

	private void UpdateGuildInfo() { }

	private void UpdateUsersOnline(int onlineAmount) { }

}

