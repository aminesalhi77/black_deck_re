namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class NetworkController : INetwork, IModuleInitialize, IModule, IModuleDestroy
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<INetworkRequest, Boolean> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <RequestsLoop>b__34_0(INetworkRequest r) { }

	}

	[CompilerGenerated]
	private struct <RequestsLoop>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkController <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public IFeatureApplication featureApplication; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestStart>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<TRequest> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public TRequest request; //Field offset: 0x0
		[Nullable(0)]
		public NetworkController <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestStartNoQueue>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<TRequest> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public TRequest request; //Field offset: 0x0
		[Nullable(0)]
		public NetworkController <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendRequest>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkController <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public INetworkRequest request; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly List<INetworkRequest> _queue; //Field offset: 0x10
	private bool _isFatalError; //Field offset: 0x18
	private int delayMilliseconds; //Field offset: 0x1C
	[CompilerGenerated]
	private Action<NetworkEventType, IError> OnNetworkEvent; //Field offset: 0x20
	[CompilerGenerated]
	private NetworkBackendApi <API>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NetworkBackendApi <PlayFab>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private NetworkBackendApi <Nakama>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private NetworkContext <Context>k__BackingField; //Field offset: 0x40
	[Nullable(2)]
	private INetworkRequest _activeRequest; //Field offset: 0x48
	private float _realtimeActiveRequest; //Field offset: 0x50

	public override event Action<NetworkEventType, IError> OnNetworkEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[NotNull]
	public private override NetworkBackendApi API
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override NetworkContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[NotNull]
	public private override NetworkBackendApi Nakama
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	[NotNull]
	public private override NetworkBackendApi PlayFab
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static NetworkController() { }

	public NetworkController() { }

	[CompilerGenerated]
	private bool <SendRequest>b__37_0() { }

	[CompilerGenerated]
	public override void add_OnNetworkEvent(Action<NetworkEventType, IError> value) { }

	[NullableContext(2)]
	private bool ContainsRequest(INetworkRequest request) { }

	private void ControllerFatalError(INetworkRequest initiator) { }

	[CompilerGenerated]
	public override NetworkBackendApi get_API() { }

	[CompilerGenerated]
	public override NetworkContext get_Context() { }

	[CompilerGenerated]
	public override NetworkBackendApi get_Nakama() { }

	public override int get_Order() { }

	[CompilerGenerated]
	public override NetworkBackendApi get_PlayFab() { }

	public override void OnDestroy() { }

	public override void OnInitialize() { }

	private void ProcessErrors(INetworkRequest request) { }

	[CompilerGenerated]
	public override void remove_OnNetworkEvent(Action<NetworkEventType, IError> value) { }

	[AsyncStateMachine(typeof(<RequestsLoop>d__34))]
	private UniTask RequestsLoop(IFeatureApplication featureApplication, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RequestStart>d__28`1))]
	public override UniTask<TRequest> RequestStart(TRequest request, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RequestStartNoQueue>d__29`1))]
	public override UniTask<TRequest> RequestStartNoQueue(TRequest request, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SendRequest>d__37))]
	private UniTask SendRequest(INetworkRequest request, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private void set_API(NetworkBackendApi value) { }

	[CompilerGenerated]
	private void set_Context(NetworkContext value) { }

	[CompilerGenerated]
	private void set_Nakama(NetworkBackendApi value) { }

	[CompilerGenerated]
	private void set_PlayFab(NetworkBackendApi value) { }

	public override void SetContext(NetworkContext context) { }

	public override void Setup() { }

	private bool WaitRequests() { }

}

