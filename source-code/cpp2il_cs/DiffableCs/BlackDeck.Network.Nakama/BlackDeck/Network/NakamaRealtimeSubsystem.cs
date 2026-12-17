namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NakamaRealtimeSubsystem : INetworkRealtimeSubsystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__20_0; //Field offset: 0x8
		[Nullable(0)]
		public static Action <>9__21_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <OnSocketClosed>b__21_0() { }

		internal void <OnSocketConnected>b__20_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public IApiChannelMessage message; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal void <OnReceivedChannelMessage>b__0() { }

	}

	[CompilerGenerated]
	private struct <ConnectAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isLocksGuilds; //Field offset: 0x18
		[Nullable(0)]
		public NakamaRealtimeSubsystem <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public int tryNumber; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		private int <nextTryNumber>5__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DisconnectAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NakamaRealtimeSubsystem <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly NetworkNakamaContext _context; //Field offset: 0x10
	private bool _isAnySetEnable; //Field offset: 0x18
	private bool _isEnable; //Field offset: 0x19
	private UniTask _connectTask; //Field offset: 0x20
	private UniTask _disconnectTask; //Field offset: 0x30
	[CompilerGenerated]
	private ISocket <Socket>k__BackingField; //Field offset: 0x40

	public override bool IsConnected
	{
		 get { } //Length: 372
	}

	public private override ISocket Socket
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NakamaRealtimeSubsystem(NetworkNakamaContext context) { }

	[CompilerGenerated]
	private bool <ConnectAsync>b__18_0() { }

	[CompilerGenerated]
	private bool <ConnectAsync>b__18_1() { }

	[CompilerGenerated]
	private bool <DisconnectAsync>b__19_0() { }

	public override void Connect(bool isLocksGuilds) { }

	[AsyncStateMachine(typeof(<ConnectAsync>d__18))]
	private UniTask ConnectAsync(CancellationToken token, int tryNumber, bool isLocksGuilds) { }

	private void CreateCallbacks() { }

	private ISocket CreateSocket(bool alternativeWebSocket, int keepAlive, int sendTimeout, int maxMessageSize) { }

	public override void Disconnect() { }

	[AsyncStateMachine(typeof(<DisconnectAsync>d__19))]
	private UniTask DisconnectAsync(CancellationToken token) { }

	public void Dispose() { }

	private void EnsureSocketExists() { }

	public override bool get_IsConnected() { }

	[CompilerGenerated]
	public override ISocket get_Socket() { }

	private void OnReceivedChannelMessage(IApiChannelMessage message) { }

	private void OnReceivedChannelPresence(IChannelPresenceEvent presence) { }

	private void OnSocketClosed() { }

	private void OnSocketConnected() { }

	[CompilerGenerated]
	private void set_Socket(ISocket value) { }

	public override void SetEnable(bool isEnable, bool isLocksGuilds) { }

}

