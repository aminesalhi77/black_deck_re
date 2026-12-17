namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildChatWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DynamicElement`2<MessageElement, MessageDynamic>, Boolean> <>9__61_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBaseChatMessage, MessageDynamic> <>9__63_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal MessageDynamic <GetMessages>b__63_0(IBaseChatMessage m) { }

		[NullableContext(0)]
		internal bool <OnUpdateMessages>b__61_0(DynamicElement<MessageElement, MessageDynamic> c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		internal void <OnOpenAnnouncementTap>b__0(DataRequestGuildChatSetCloseAnnouncementRevision _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18

		public <>c__DisplayClass51_0() { }

		internal void <OnCloseAnnouncementTap>b__0(DataRequestGuildChatSetCloseAnnouncementRevision _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		[Nullable(0)]
		public DynamicElement<MessageElement, MessageDynamic> lastMessage; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		[NullableContext(0)]
		internal bool <OnUpdateMessages>b__1(MessageElement v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public IBaseChatMessage lastElement; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		[NullableContext(0)]
		internal bool <UpdateNewCountAsync>b__0(MessageElement v) { }

	}

	[CompilerGenerated]
	private struct <EnableUpdateNewCountAsync>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnMessageSendAsync>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string messageText; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnUpdateMessagesAsync>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetScrollShiftAsync>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		public float shift; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateFragmentsCountsAsync>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateNewCountAsync>d__73 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateUserInfoAsync>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public GuildChatWindow <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private GameObject normalState; //Field offset: 0x128
	[SerializeField]
	private GameObject loadingState; //Field offset: 0x130
	[SerializeField]
	private RectTransform canvasRectTransform; //Field offset: 0x138
	[SerializeField]
	private GuildIcon guildIcon; //Field offset: 0x140
	[SerializeField]
	private ChatLoadingDynamicScroll chatLoadingDynamicScroll; //Field offset: 0x148
	[SerializeField]
	private CanvasGroup scrollCanvasGroup; //Field offset: 0x150
	[SerializeField]
	private TMP_Text onlineText; //Field offset: 0x158
	[SerializeField]
	private TMP_InputField messagesInput; //Field offset: 0x160
	[SerializeField]
	private TMP_Text announcementText; //Field offset: 0x168
	[SerializeField]
	private TMP_Text newCountText; //Field offset: 0x170
	[SerializeField]
	private TMP_Text fragmentsUpCountText; //Field offset: 0x178
	[SerializeField]
	private TMP_Text fragmentsDownCountText; //Field offset: 0x180
	[SerializeField]
	private RectTransform announcementRect; //Field offset: 0x188
	[SerializeField]
	private RectTransform fragmentsArrowUpRect; //Field offset: 0x190
	[SerializeField]
	private GameObject announcementPanelState; //Field offset: 0x198
	[SerializeField]
	private GameObject openAnnouncementButtonState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject arrowDownState; //Field offset: 0x1A8
	[SerializeField]
	private GameObject newCountState; //Field offset: 0x1B0
	[SerializeField]
	private GameObject fragmentsUpCountState; //Field offset: 0x1B8
	[SerializeField]
	private GameObject fragmentsDownCountState; //Field offset: 0x1C0
	[SerializeField]
	private RequestFragmentsButton requestFragmentsButton; //Field offset: 0x1C8
	[SerializeField]
	private float keyboardShift; //Field offset: 0x1D0
	[SerializeField]
	private int announcementHeightMin; //Field offset: 0x1D4
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1D8
	private IFeatureGuildChat _featureGuildChat; //Field offset: 0x1E0
	private IFeatureArena _featureArena; //Field offset: 0x1E8
	private IChatNewMessagesLabel _newMessagesLabel; //Field offset: 0x1F0
	private string _lastReadMessageId; //Field offset: 0x1F8
	private long _lastReadMessageCreateTime; //Field offset: 0x200
	private Tween _arrowTween; //Field offset: 0x208
	private IBaseChatMessage _oldMessage; //Field offset: 0x210
	private IBaseChatMessage _newMessage; //Field offset: 0x218
	private int _keyboardHeight; //Field offset: 0x220
	private float _keyboardHeightFloat; //Field offset: 0x224
	private bool _isEnableUpdateNewCount; //Field offset: 0x228
	private int _startContentTop; //Field offset: 0x22C
	private Vector2 _startFragmentsArrowUpRectAnchoredPosition; //Field offset: 0x230

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildChatWindow() { }

	private void CheckSaveLastReadMessage() { }

	[AsyncStateMachine(typeof(<EnableUpdateNewCountAsync>d__84))]
	private UniTask EnableUpdateNewCountAsync(CancellationToken token) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private int GetKeyboardSize() { }

	private IEnumerable<MessageDynamic> GetMessages() { }

	private void LateUpdate() { }

	private void OnArrowDownEnd() { }

	public void OnArrowDownTap() { }

	protected virtual void OnClose() { }

	public void OnCloseAnnouncementTap() { }

	public virtual void OnCreate() { }

	private void OnFragmentsArrowEnd() { }

	public void OnFragmentsArrowTap(bool isUp) { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	private char OnGuildChatMessageValidate(string input, int charIndex, char addedChar) { }

	public void OnGuildTap() { }

	private void OnLoadingStart(bool isNext) { }

	public void OnMessageSend(string messageText) { }

	[AsyncStateMachine(typeof(<OnMessageSendAsync>d__54))]
	private UniTask OnMessageSendAsync(string messageText, CancellationToken token) { }

	public void OnMessageTap() { }

	protected virtual void OnOpen() { }

	public void OnOpenAnnouncementTap() { }

	public void OnScrollChanged(Vector2 position) { }

	private void OnUpdateMessages() { }

	[AsyncStateMachine(typeof(<OnUpdateMessagesAsync>d__62))]
	private UniTask OnUpdateMessagesAsync(CancellationToken token) { }

	private void OnWorkChatChanged() { }

	private void ReadAnnouncement() { }

	private void RefreshGuild(NetworkGuildInfo guildInfo) { }

	protected virtual void ResetWindow() { }

	private void SetFragmentsCountState(int fragmentsCount, GameObject fragmentsCountState, TMP_Text fragmentsCountText) { }

	private void SetKeyboardHeight(int newKeyboardHeight, float newKeyboardHeightFloat) { }

	private void SetScrollShift(float shift, bool isFirstPass) { }

	[AsyncStateMachine(typeof(<SetScrollShiftAsync>d__83))]
	private UniTask SetScrollShiftAsync(float shift, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__59))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupRequestFragmentButton() { }

	private void Update() { }

	private void UpdateAnnouncementPanel() { }

	private void UpdateFragmentsCounts() { }

	[AsyncStateMachine(typeof(<UpdateFragmentsCountsAsync>d__75))]
	private UniTask UpdateFragmentsCountsAsync(CancellationToken token) { }

	private void UpdateNewCount() { }

	[AsyncStateMachine(typeof(<UpdateNewCountAsync>d__73))]
	private UniTask UpdateNewCountAsync(CancellationToken token) { }

	private void UpdateUserInfo() { }

	[AsyncStateMachine(typeof(<UpdateUserInfoAsync>d__78))]
	private UniTask UpdateUserInfoAsync(CancellationToken token) { }

	private void UpdateUsersOnline(int onlineAmount) { }

}

