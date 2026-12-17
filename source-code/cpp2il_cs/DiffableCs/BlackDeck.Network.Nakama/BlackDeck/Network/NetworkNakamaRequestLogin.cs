namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestLogin : NetworkNakamaRequestNoContext<NetworkResultLogin>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public SayKitNetworkConfig settings; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal int <Send>b__0(IList<Retry> _, int _, Random _) { }

	}

	[CompilerGenerated]
	private struct <RequestAccount>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<IApiAccount> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IClient client; //Field offset: 0x20
		[Nullable(0)]
		public ISession session; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private TaskAwaiter<IApiAccount> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestUpdateAccount>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ISession session; //Field offset: 0x20
		public bool create; //Field offset: 0x28
		[Nullable(0)]
		public IClient client; //Field offset: 0x30
		[Nullable(0)]
		public string displayName; //Field offset: 0x38
		[Nullable(0)]
		public string lang; //Field offset: 0x40
		public CancellationToken cancellationToken; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Send>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestLogin <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IClient <client>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ISession <session>5__3; //Field offset: 0x30
		[Nullable(0)]
		private NetworkNakamaTimeTracker <timeTracker>5__4; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<ISession> <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<ValueTuple<IApiAccount, JObject, Boolean>> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private readonly LoadBalancerSession <LoadBalancerSession>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <CreateAccount>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private LoginProviderType <Type>k__BackingField; //Field offset: 0x4C

	public virtual string AnalyticsName
	{
		 get { } //Length: 132
	}

	public private bool CreateAccount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[Nullable(2)]
	public LoadBalancerSession LoadBalancerSession
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public private string Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private LoginProviderType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkNakamaRequestLogin(LoginProviderType type, string token, LoadBalancerSession loadBalancerSession, bool createAccount) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public bool get_CreateAccount() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public LoadBalancerSession get_LoadBalancerSession() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<RequestAccount>d__17))]
	private static UniTask<IApiAccount> RequestAccount(IClient client, ISession session, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<RequestUpdateAccount>d__18))]
	private static UniTask<Boolean> RequestUpdateAccount(IClient client, ISession session, bool create, string displayName, string lang, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Send>d__16))]
	public virtual UniTask Send(CancellationToken token) { }

	[CompilerGenerated]
	private void set_CreateAccount(bool value) { }

	[CompilerGenerated]
	private void set_Token(string value) { }

	[CompilerGenerated]
	private void set_Type(LoginProviderType value) { }

}

