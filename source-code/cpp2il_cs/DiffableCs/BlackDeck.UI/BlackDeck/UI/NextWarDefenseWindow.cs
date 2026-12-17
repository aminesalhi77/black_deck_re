namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class NextWarDefenseWindow : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarChampion, Boolean> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateInfo>b__29_0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private struct <OpenDeckBuilderWindow>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NextWarDefenseWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private GuildIcon guildIcon; //Field offset: 0x118
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x120
	[SerializeField]
	[Space]
	private Castle defenseCastle; //Field offset: 0x128
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x130
	[SerializeField]
	private TMP_Text championCountText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text decksCountText; //Field offset: 0x140
	[SerializeField]
	private ChampionLabel championLabel; //Field offset: 0x148
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x150
	private IFeatureGuilds _featureGuilds; //Field offset: 0x158
	private IFeatureTimer _featureTimer; //Field offset: 0x160
	private IFeatureDecks _featureDecks; //Field offset: 0x168
	private IFeatureTutorial _featureTutorial; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public NextWarDefenseWindow() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	public void OnChampionsTapHandler() { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildTap() { }

	private void OnGuildWarsChanged() { }

	public void OnInfoButtonTap() { }

	public void OnManageDecksTap() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	public virtual void OnVisible() { }

	[AsyncStateMachine(typeof(<OpenDeckBuilderWindow>d__28))]
	private UniTask OpenDeckBuilderWindow(CancellationToken token) { }

	public void OpenGuildChatOnClick() { }

	protected virtual void ResetWindow() { }

	private void TriggerOpen() { }

	private void UpdateGuildInfo() { }

	private void UpdateInfo() { }

	private void UpdateUsersOnline(int onlineAmount) { }

}

