namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildInfoPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <JoinAsync>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildInfoPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private bool <isUseSearchFilters>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LeaveTapAsync>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildInfoPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<NetworkUserInfo> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshAsync>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildInfoPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private GuildProgressPanel guildProgressPanel; //Field offset: 0x120
	[SerializeField]
	private GuildIcon icon; //Field offset: 0x128
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text languageText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text deckPowerText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text countText; //Field offset: 0x150
	[SerializeField]
	private TMP_Text joinLockedText; //Field offset: 0x158
	[SerializeField]
	private TMP_Text sendRequestLockedText; //Field offset: 0x160
	[SerializeField]
	private GameObject joinButtonState; //Field offset: 0x168
	[SerializeField]
	private GameObject sendRequestButtonState; //Field offset: 0x170
	[SerializeField]
	private GameObject joinLockedButtonState; //Field offset: 0x178
	[SerializeField]
	private GameObject sendRequestLockedButtonState; //Field offset: 0x180
	[SerializeField]
	private GameObject joinDisabledButtonState; //Field offset: 0x188
	[SerializeField]
	private GameObject sendRequestDisabledButtonState; //Field offset: 0x190
	[SerializeField]
	private GameObject requestSentButtonState; //Field offset: 0x198
	[SerializeField]
	private GameObject rejectedButtonState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject editButtonState; //Field offset: 0x1A8
	[SerializeField]
	private GameObject guildMessageButtonState; //Field offset: 0x1B0
	[SerializeField]
	private GameObject leaveButtonState; //Field offset: 0x1B8
	[SerializeField]
	private GameObject searchButtonState; //Field offset: 0x1C0
	[SerializeField]
	private GameObject joinFullButtonState; //Field offset: 0x1C8
	[SerializeField]
	private EffectScroll playersScroll; //Field offset: 0x1D0
	[SerializeField]
	private Transform playersRoot; //Field offset: 0x1D8
	[SerializeField]
	private RectTransform joinDisabledButtonRect; //Field offset: 0x1E0
	[SerializeField]
	private RectTransform sendRequestDisabledButtonRect; //Field offset: 0x1E8
	[SerializeField]
	private RectTransform requestSentButtonRect; //Field offset: 0x1F0
	[SerializeField]
	private RectTransform rejectedButtonRect; //Field offset: 0x1F8
	[SerializeField]
	private RectTransform guildMessageButtonRect; //Field offset: 0x200
	[SerializeField]
	[Space]
	private RectTransform guildShardPanelRect; //Field offset: 0x208
	[SerializeField]
	private TMP_Text guildShardText; //Field offset: 0x210
	private IFeatureGuilds _featureGuilds; //Field offset: 0x218
	private IFeatureArena _featureArena; //Field offset: 0x220
	private IFeatureTimer _featureTimer; //Field offset: 0x228
	private IFeatureRank _featureRank; //Field offset: 0x230
	private readonly GuildInfoUpdater _guildInfoUpdater; //Field offset: 0x238
	private readonly List<GuildPlayerInfo> _players; //Field offset: 0x240
	private bool _isHaveGuild; //Field offset: 0x248
	private bool _isMyGuild; //Field offset: 0x249
	private IRankLock _lockRank; //Field offset: 0x250

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<JoinAsync>d__61))]
	private UniTaskVoid JoinAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<LeaveTapAsync>d__60))]
	private UniTaskVoid LeaveTapAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnEditTap() { }

	private void OnGuildChanged() { }

	private void OnGuildLeave() { }

	public void OnGuildMessageTap() { }

	private void OnGuildRemoved(string guildId) { }

	public void OnJoinDisabledTap() { }

	public void OnJoinFullTap() { }

	public void OnJoinLockedTap() { }

	public void OnJoinTap() { }

	public void OnLeaveTap() { }

	protected virtual void OnOpen() { }

	public void OnRejectedTap() { }

	public void OnRequestSentTap() { }

	public void OnSearchTap() { }

	public void OnSendRequestDisabledTap() { }

	public void OnSendRequestLockedTap() { }

	public void OnSendRequestTap() { }

	public void OnShardTap() { }

	private void Refresh() { }

	[AsyncStateMachine(typeof(<RefreshAsync>d__63))]
	private UniTask RefreshAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	public void SetGuildInfo(NetworkGuildInfo guildInfo) { }

}

