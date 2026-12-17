namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureGuildChat : FeatureBase, IFeatureGuildChat, IFeature, IFeatureUpdate
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<BaseChatMessage, Boolean> <>9__78_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetJoinRequestCount>b__78_0(BaseChatMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		[Nullable(0)]
		public INetworkRealtimeSubsystem realtimeSubsystem; //Field offset: 0x10

		public <>c__DisplayClass65_0() { }

		internal bool <StartChatInternalAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		[Nullable(0)]
		public BaseChatMessage firstMessage; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		internal bool <CheckMergeOldMessages>b__0(BaseChatMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		[Nullable(0)]
		public string lastReadMessageId; //Field offset: 0x10

		public <>c__DisplayClass70_0() { }

		internal bool <UpdateNewMessagesLabel>b__0(BaseChatMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass71_0() { }

		[NullableContext(0)]
		internal bool <SaveLastReadMessage>b__0(IApiChannelMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public string lastReadMessageId; //Field offset: 0x10
		[Nullable(0)]
		public BaseChatMessage lastMessage; //Field offset: 0x18

		public <>c__DisplayClass73_0() { }

		[NullableContext(0)]
		internal bool <GetNewCount>b__0(BaseChatMessage m) { }

		internal bool <GetNewCount>b__1(BaseChatMessage m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		[Nullable(0)]
		public IApiChannelMessage eventMessage; //Field offset: 0x10

		public <>c__DisplayClass79_0() { }

		internal bool <OnUpdate>b__0(BaseChatMessage m) { }

		internal bool <OnUpdate>b__1(BaseChatMessage m) { }

	}

	[CompilerGenerated]
	private struct <CheckToClearCursor>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IError error; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetCursor> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetMessagesAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public bool isNext; //Field offset: 0x30
		public bool isSetDirty; //Field offset: 0x31
		[Nullable(0)]
		private CancellationTokenSource <sourceManual>5__2; //Field offset: 0x38
		[Nullable(0)]
		private CancellationTokenSource <sourceCombined>5__3; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkResultListChannelMessages> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetMessagesInternalAsync>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkResultListChannelMessages> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x20
		public bool isNext; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		public bool isSetDirty; //Field offset: 0x38
		private bool <isUseNextCursor>5__2; //Field offset: 0x39
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultListChannelMessages> <requestMessages>5__3; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultListChannelMessages>> <>u__1; //Field offset: 0x48
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Restart>d__99 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		private CancellationToken <token>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveLastReadMessageAsync>d__93 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultListChannelMessages>> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetCursor> <>u__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetLastReadMessage> <>u__4; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveLastReadMessageReplacedAsync>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private CancellationTokenSource <sourceManual>5__2; //Field offset: 0x28
		[Nullable(0)]
		private CancellationTokenSource <sourceCombined>5__3; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartChatAsync>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartChatInternalAsync>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private <>c__DisplayClass65_0 <>8__1; //Field offset: 0x28
		[Nullable(0)]
		private NetworkResultListChannelMessages <requestMessages>5__2; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkGuildInfo> <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultJoinChat>> <>u__3; //Field offset: 0x60
		[Nullable(0)]
		private Awaiter<NetworkResultListChannelMessages> <>u__4; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetCursor> <>u__5; //Field offset: 0x90
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultListChannelMessages>> <>u__6; //Field offset: 0xA8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteTextMessage>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGuildChat <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public string message; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGuildChatSetSentMessagesCount> <>u__3; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const int ChatProtocol = 1; //Field offset: 0x0
	public const int ChatProtocolLegacy = -1; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnWorkChatChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnMessagesChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnUsersChanged; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnLastReadMessageChanged; //Field offset: 0x28
	private IFeatureGuilds _featureGuilds; //Field offset: 0x30
	private IFeatureTimer _featureTimer; //Field offset: 0x38
	private IFeatureArena _featureArena; //Field offset: 0x40
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x48
	private INetworkBackendGuildsApi _backendGuildsApi; //Field offset: 0x50
	private bool _isWorkChat; //Field offset: 0x58
	private bool _isGetAllMessages; //Field offset: 0x59
	private bool _forward; //Field offset: 0x5A
	private bool _isBackForwardOverride; //Field offset: 0x5B
	private string _channelId; //Field offset: 0x60
	private readonly List<BaseChatMessage> _messages; //Field offset: 0x68
	private readonly List<BaseChatMessage> _onlyMessages; //Field offset: 0x70
	private readonly List<BaseChatMessage> _newMessages; //Field offset: 0x78
	private readonly List<BaseChatMessage> _oldMessages; //Field offset: 0x80
	private string _prevCursor; //Field offset: 0x88
	private string _nextCursor; //Field offset: 0x90
	private string _oldPrevCursor; //Field offset: 0x98
	private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages; //Field offset: 0xA0
	private bool _isDirtyMessages; //Field offset: 0xA8
	private readonly Dictionary<String, IUserPresence> _users; //Field offset: 0xB0
	private bool _isDirtyUsers; //Field offset: 0xB8
	private bool _isCleaning; //Field offset: 0xB9
	private ChatNewMessagesLabel _newMessagesLabel; //Field offset: 0xC0
	private readonly List<CandidateNextChatCursor> _candidatesNextChatCursor; //Field offset: 0xC8
	private readonly List<CandidateNextChatCursor> _newCandidatesNextChatCursor; //Field offset: 0xD0
	private UniTask _startChatInternalAsync; //Field offset: 0xD8
	private UniTask _saveLastReadMessageAsync; //Field offset: 0xE8
	private int _lastReadMessageIndex; //Field offset: 0xF8
	private string _lastReadMessageId; //Field offset: 0x100
	private long _lastReadMessageCreateTime; //Field offset: 0x108
	private NetworkResultListChannelMessages _newMessagesRequest; //Field offset: 0x110
	private CancellationTokenSource _connectTokenSourceManual; //Field offset: 0x118
	private CancellationTokenSource _connectTokenSourceCombined; //Field offset: 0x120
	private CancellationTokenSource _getMessagesSourceManual; //Field offset: 0x128
	private CancellationTokenSource _saveTokenSourceManual; //Field offset: 0x130

	public override event Action OnLastReadMessageChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnMessagesChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnUsersChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnWorkChatChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override bool IsWorkChat
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IBaseChatMessage> Messages
	{
		 get { } //Length: 8
	}

	public override CancellationToken Token
	{
		 get { } //Length: 28
	}

	public override IReadOnlyDictionary<String, IUserPresence> Users
	{
		 get { } //Length: 8
	}

	public FeatureGuildChat() { }

	[CompilerGenerated]
	private void <RemoveMessage>b__89_0(DataRequestGuildChatSetLastReadMessage _) { }

	[CompilerGenerated]
	private bool <Restart>b__99_0() { }

	[CompilerGenerated]
	private void <SaveLastReadMessage>b__71_1(DataRequestGuildChatSetLastReadMessage _) { }

	[CompilerGenerated]
	private bool <StartChatAsync>b__64_0() { }

	[CompilerGenerated]
	private bool <WriteTextMessage>b__72_0() { }

	[CompilerGenerated]
	public override void add_OnLastReadMessageChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnMessagesChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnUsersChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnWorkChatChanged(Action value) { }

	private void AddMessage(IApiChannelMessage message, int index = -1, bool isSetDirty = true, bool isMainList = true) { }

	private void AddMessageInLastCandidateNextChatCursor(List<CandidateNextChatCursor> candidates, IApiChannelMessage message) { }

	private void AddUsers(IEnumerable<IUserPresence> users) { }

	private void CheckFragmentsHelp(BaseChatMessage message) { }

	public override void CheckGuildFragments(NetworkGuildData guildData) { }

	private void CheckMergeOldMessages() { }

	[AsyncStateMachine(typeof(<CheckToClearCursor>d__66))]
	[NullableContext(2)]
	public UniTask CheckToClearCursor(IError error, CancellationToken token) { }

	private void Clear() { }

	public override bool get_IsWorkChat() { }

	public override IReadOnlyList<IBaseChatMessage> get_Messages() { }

	public override CancellationToken get_Token() { }

	public override IReadOnlyDictionary<String, IUserPresence> get_Users() { }

	public override int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp) { }

	public override int GetJoinRequestCount() { }

	[AsyncStateMachine(typeof(<GetMessagesAsync>d__67))]
	public override UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token) { }

	[AsyncStateMachine(typeof(<GetMessagesInternalAsync>d__68))]
	private UniTask<NetworkResultListChannelMessages> GetMessagesInternalAsync(bool isNext, bool isSetDirty, CancellationToken token) { }

	public override int GetNewCount(string lastReadMessageId) { }

	public override string GetNextCursor() { }

	public override string GetPrevCursor() { }

	public override bool IsAutoLoadNext() { }

	public override bool IsAutoLoadPrev() { }

	public bool IsSupportGuilds() { }

	private void Kill() { }

	public virtual void OnDispose() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public virtual void OnInitialized() { }

	private void OnReceivedChannelMessage(IEventBase eventBase) { }

	private void OnReceivedChannelPresence(IEventBase eventBase) { }

	private void OnRoleChanged(bool isPromoted) { }

	private void OnSocketClosed() { }

	private void OnSocketConnected() { }

	public override void OnUpdate(float deltaTime) { }

	[CompilerGenerated]
	public override void remove_OnLastReadMessageChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnMessagesChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnUsersChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnWorkChatChanged(Action value) { }

	private void RemoveMessage(int index, BaseChatMessage chatMessage) { }

	[AsyncStateMachine(typeof(<Restart>d__99))]
	private UniTask Restart() { }

	public override bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime) { }

	[AsyncStateMachine(typeof(<SaveLastReadMessageAsync>d__93))]
	private UniTask SaveLastReadMessageAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<SaveLastReadMessageReplacedAsync>d__92))]
	private UniTask SaveLastReadMessageReplacedAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<StartChatAsync>d__64))]
	public UniTask StartChatAsync(CancellationToken token) { }

	[AsyncStateMachine(typeof(<StartChatInternalAsync>d__65))]
	private UniTask StartChatInternalAsync(CancellationToken token) { }

	public override void TransitionToNewMessages() { }

	public override void TransitionToNewMessagesEnd() { }

	private void UpdateJoinRequest(BaseChatMessage baseMessage, NetworkChatMessage messageInfo) { }

	private void UpdateMessage(int index, BaseChatMessage chatMessage, IApiChannelMessage message) { }

	public override IChatNewMessagesLabel UpdateNewMessagesLabel() { }

	private void UpdateUserInfo(NetworkUserInfo userInfo) { }

	private void UpdateUserInfo(List<BaseChatMessage> messages, NetworkUserInfo userInfo) { }

	[AsyncStateMachine(typeof(<WriteTextMessage>d__72))]
	public override UniTask WriteTextMessage(string message, CancellationToken token) { }

}

