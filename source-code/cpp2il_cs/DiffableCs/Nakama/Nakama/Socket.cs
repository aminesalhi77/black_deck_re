namespace Nakama;

public class Socket : ISocket
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass122_0
	{
		public Socket <>4__this; //Field offset: 0x10
		public WebSocketMessageEnvelope envelope; //Field offset: 0x18
		public TaskCompletionSource<WebSocketMessageEnvelope> completer; //Field offset: 0x20

		public <>c__DisplayClass122_0() { }

		internal void <SendAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <JoinChatAsync>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IChannel> <>t__builder; //Field offset: 0x8
		public Socket <>4__this; //Field offset: 0x20
		public bool hidden; //Field offset: 0x28
		public bool persistence; //Field offset: 0x29
		public string target; //Field offset: 0x30
		public ChannelType type; //Field offset: 0x38
		private TaskAwaiter<WebSocketMessageEnvelope> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__122 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<WebSocketMessageEnvelope> <>t__builder; //Field offset: 0x8
		public Socket <>4__this; //Field offset: 0x20
		public WebSocketMessageEnvelope envelope; //Field offset: 0x28
		private <>c__DisplayClass122_0 <>8__1; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter<WebSocketMessageEnvelope> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteChatMessageAsync>d__118 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IChannelMessageAck> <>t__builder; //Field offset: 0x8
		public Socket <>4__this; //Field offset: 0x20
		public string channelId; //Field offset: 0x28
		public string content; //Field offset: 0x30
		private TaskAwaiter<WebSocketMessageEnvelope> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private int _cid; //Field offset: 0x10
	[CompilerGenerated]
	private Action Closed; //Field offset: 0x18
	[CompilerGenerated]
	private Action Connected; //Field offset: 0x20
	[CompilerGenerated]
	private Action<IApiChannelMessage> ReceivedChannelMessage; //Field offset: 0x28
	[CompilerGenerated]
	private Action<IChannelPresenceEvent> ReceivedChannelPresence; //Field offset: 0x30
	[CompilerGenerated]
	private Action<Exception> ReceivedError; //Field offset: 0x38
	[CompilerGenerated]
	private Action<IMatchmakerMatched> ReceivedMatchmakerMatched; //Field offset: 0x40
	[CompilerGenerated]
	private Action<IMatchState> ReceivedMatchState; //Field offset: 0x48
	[CompilerGenerated]
	private Action<IMatchPresenceEvent> ReceivedMatchPresence; //Field offset: 0x50
	[CompilerGenerated]
	private Action<IApiNotification> ReceivedNotification; //Field offset: 0x58
	[CompilerGenerated]
	private Action<IStatusPresenceEvent> ReceivedStatusPresence; //Field offset: 0x60
	[CompilerGenerated]
	private Action<IStreamPresenceEvent> ReceivedStreamPresence; //Field offset: 0x68
	[CompilerGenerated]
	private Action<IStreamState> ReceivedStreamState; //Field offset: 0x70
	[CompilerGenerated]
	private Action<IParty> ReceivedParty; //Field offset: 0x78
	[CompilerGenerated]
	private Action<IPartyClose> ReceivedPartyClose; //Field offset: 0x80
	[CompilerGenerated]
	private Action<IPartyData> ReceivedPartyData; //Field offset: 0x88
	[CompilerGenerated]
	private Action<IPartyJoinRequest> ReceivedPartyJoinRequest; //Field offset: 0x90
	[CompilerGenerated]
	private Action<IPartyLeader> ReceivedPartyLeader; //Field offset: 0x98
	[CompilerGenerated]
	private Action<IPartyPresenceEvent> ReceivedPartyPresence; //Field offset: 0xA0
	[CompilerGenerated]
	private Action<IPartyMatchmakerTicket> ReceivedPartyMatchmakerTicket; //Field offset: 0xA8
	[CompilerGenerated]
	private ILogger <Logger>k__BackingField; //Field offset: 0xB0
	private readonly ISocketAdapter _adapter; //Field offset: 0xB8
	private readonly Uri _baseUri; //Field offset: 0xC0
	private readonly Dictionary<String, TaskCompletionSource`1<WebSocketMessageEnvelope>> _responses; //Field offset: 0xC8
	private readonly TimeSpan _sendTimeoutSec; //Field offset: 0xD0
	private readonly object _responsesLock; //Field offset: 0xD8

	public override event Action Closed
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action Connected
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<IApiChannelMessage> ReceivedChannelMessage
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<IChannelPresenceEvent> ReceivedChannelPresence
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override bool IsConnected
	{
		 get { } //Length: 164
	}

	public override bool IsConnecting
	{
		 get { } //Length: 164
	}

	public ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Socket(string scheme, string host, int port, ISocketAdapter adapter, int sendTimeoutSec = 10) { }

	[CompilerGenerated]
	private void <.ctor>b__75_0() { }

	[CompilerGenerated]
	private void <.ctor>b__75_1() { }

	[CompilerGenerated]
	private void <.ctor>b__75_2(Exception e) { }

	[CompilerGenerated]
	public override void add_Closed(Action value) { }

	[CompilerGenerated]
	public override void add_Connected(Action value) { }

	[CompilerGenerated]
	public override void add_ReceivedChannelMessage(Action<IApiChannelMessage> value) { }

	[CompilerGenerated]
	public override void add_ReceivedChannelPresence(Action<IChannelPresenceEvent> value) { }

	public override Task CloseAsync() { }

	public override Task ConnectAsync(ISession session, bool appearOnline = false, int connectTimeoutSec = 30, string langTag = "en") { }

	public static ISocket From(IClient client, ISocketAdapter adapter) { }

	public override bool get_IsConnected() { }

	public override bool get_IsConnecting() { }

	[CompilerGenerated]
	public ILogger get_Logger() { }

	[AsyncStateMachine(typeof(<JoinChatAsync>d__86))]
	public override Task<IChannel> JoinChatAsync(string target, ChannelType type, bool persistence = false, bool hidden = false) { }

	private void ProcessMessage(ArraySegment<Byte> buffer) { }

	[CompilerGenerated]
	public override void remove_Closed(Action value) { }

	[CompilerGenerated]
	public override void remove_Connected(Action value) { }

	[CompilerGenerated]
	public override void remove_ReceivedChannelMessage(Action<IApiChannelMessage> value) { }

	[CompilerGenerated]
	public override void remove_ReceivedChannelPresence(Action<IChannelPresenceEvent> value) { }

	[AsyncStateMachine(typeof(<SendAsync>d__122))]
	private Task<WebSocketMessageEnvelope> SendAsync(WebSocketMessageEnvelope envelope) { }

	[CompilerGenerated]
	public void set_Logger(ILogger value) { }

	public virtual string ToString() { }

	[AsyncStateMachine(typeof(<WriteChatMessageAsync>d__118))]
	public override Task<IChannelMessageAck> WriteChatMessageAsync(string channelId, string content) { }

}

