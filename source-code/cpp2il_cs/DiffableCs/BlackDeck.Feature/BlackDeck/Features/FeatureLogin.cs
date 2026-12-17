namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class FeatureLogin : FeatureBase, IFeatureLogin, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__8_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__40_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__41_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__42_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__43_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__45_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__47_1; //Field offset: 0x38
		[Nullable(0)]
		public static Action <>9__50_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<AuthProvider, Boolean> <>9__60_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CheckPlayFab>b__43_0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <GetDeviceId>b__40_0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <Link>b__47_1(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <Login>b__42_0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <LoginNakama>b__41_0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <OnInitialized>b__8_0(AuthProvider provider) { }

		[NullableContext(0)]
		internal bool <OnLoading>b__60_0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <Select>b__45_0(AuthProvider providerCheck) { }

		internal void <TryShowLoginButton>b__50_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public LoginProviderType providerType; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		[NullableContext(0)]
		internal bool <IsLinked>b__0(AuthProvider provider) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
		public ValueTuple<IAuthProvider, NetworkContext> selected; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <Select>b__1(AuthProvider providerCheck) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		public LoginProviderType type; //Field offset: 0x10

		public <>c__DisplayClass46_0() { }

		[NullableContext(0)]
		internal bool <Cancel>b__0(AuthProvider providerCheck) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public LoginProviderType type; //Field offset: 0x10

		public <>c__DisplayClass47_0() { }

		[NullableContext(0)]
		internal bool <Link>b__0(AuthProvider providerCheck) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public LoginProviderType providerType; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal bool <UnLink>b__0(AuthProvider providerCheck) { }

		[NullableContext(0)]
		internal bool <UnLink>b__1(PlayerCredentials credentials) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public AuthProvider provider; //Field offset: 0x10
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		internal void <TryShowLoginButton>b__2() { }

	}

	[CompilerGenerated]
	private struct <CheckPlayFab>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private AuthProvider <providerMain>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckPlayFab>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AuthProvider providerMain; //Field offset: 0x18
		[Nullable(0)]
		public string authToken; //Field offset: 0x20
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		public NetworkContext context; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateEmptyPlayFabLink>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkContext nakamaContext; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CreateNewAccount>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private NetworkContext <currentContext>5__2; //Field offset: 0x28
		[Nullable(0)]
		private string <nakamaBackendLinkId>5__3; //Field offset: 0x30
		[Nullable(0)]
		private string <nakamaBackendLinkToken>5__4; //Field offset: 0x38
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultLogin> <playFabLoginResult>5__5; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Link>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LoginProviderType type; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass47_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private AuthProvider <providerLink>5__2; //Field offset: 0x38
		[Nullable(0)]
		private AuthProvider <providerMain>5__3; //Field offset: 0x40
		[Nullable(0)]
		private NetworkContext <currentContext>5__4; //Field offset: 0x48
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultLogin> <nakamaLoginResult>5__5; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private INetwork <>7__wrap5; //Field offset: 0x68
		[Nullable(0)]
		private NetworkBackendApi <>7__wrap6; //Field offset: 0x70
		private LoginProviderType <>7__wrap7; //Field offset: 0x78
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x80
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__3; //Field offset: 0x98
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__4; //Field offset: 0xB0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Login>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<NetworkResultLogin> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public LoadBalancerSession loadBalancerSession; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private AuthProvider <providerMain>5__2; //Field offset: 0x38
		[Nullable(0)]
		private string <authToken>5__3; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__3; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoginNakama>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<NetworkRequestBase2`1<NetworkResultLogin>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private AuthProvider <providerMain>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLoading>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private AuthProvider <providerMain>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RelinkAuth>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LoginProviderType providerType; //Field offset: 0x18
		[Nullable(0)]
		public string token; //Field offset: 0x20
		[Nullable(0)]
		public NetworkContext contextFrom; //Field offset: 0x28
		[Nullable(0)]
		public NetworkContext contextTo; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Select>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
		public ValueTuple<IAuthProvider, NetworkContext> selected; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public LoginSourceType source; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
		public ValueTuple<IAuthProvider, NetworkContext> rejected; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass45_0 <>8__1; //Field offset: 0x50
		[Nullable(0)]
		private AuthProvider <providerMain>5__2; //Field offset: 0x58
		[Nullable(0)]
		private AuthProvider <providerSelected>5__3; //Field offset: 0x60
		[Nullable(0)]
		private NetworkContext <selectedContext>5__4; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		[Nullable(0)]
		private NetworkContext <currentContext>5__5; //Field offset: 0x80
		private LoginProviderType <>7__wrap5; //Field offset: 0x88
		[Nullable(0)]
		private Awaiter<String> <>u__2; //Field offset: 0x90
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultLogin> <nakamaLoginResult>5__7; //Field offset: 0xA8
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__3; //Field offset: 0xB0
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__4; //Field offset: 0xC8
		[Nullable(0)]
		private string <linkToken>5__8; //Field offset: 0xE0
		[Nullable(0)]
		private INetwork <>7__wrap8; //Field offset: 0xE8
		[Nullable(0)]
		private NetworkBackendApi <>7__wrap9; //Field offset: 0xF0
		[Nullable(0)]
		private object <>7__wrap10; //Field offset: 0xF8
		private int <>7__wrap11; //Field offset: 0x100

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryLinkCurrentDeviceId>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IAuthProvider provider; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		public NetworkContext context; //Field offset: 0x28
		[Nullable(0)]
		private string <deviceId>5__2; //Field offset: 0x30
		[Nullable(0)]
		private string <authToken>5__3; //Field offset: 0x38
		[Nullable(0)]
		private string <key>5__4; //Field offset: 0x40
		private int <valueCheck>5__5; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultEmpty> <request>5__6; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<String> <>u__1; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__2; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnLink>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LoginProviderType providerType; //Field offset: 0x18
		[Nullable(0)]
		public FeatureLogin <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass48_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private AuthProvider <providerUnLink>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private NetworkRequestBase2<NetworkResultLogin> <playFabCheck>5__3; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultLogin>> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private INetwork <>7__wrap3; //Field offset: 0x70
		[Nullable(0)]
		private NetworkBackendApi <>7__wrap4; //Field offset: 0x78
		private LoginProviderType <>7__wrap5; //Field offset: 0x80
		[Nullable(0)]
		private Awaiter<String> <>u__3; //Field offset: 0x88
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__4; //Field offset: 0xA0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static ILogger _logger; //Field offset: 0x0
	private AccountLoginButtonWindow _accountLoginButton; //Field offset: 0x10
	private readonly List<AuthProvider> _providers; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private LoadBalancerSession <LoadBalancerSession>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Action<LoginSourceType, IAuthProvider> OnLogin; //Field offset: 0x28
	[CompilerGenerated]
	private Action<LoginSourceType, IAuthProvider> OnLogout; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 0, 1, 1})]
	private Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> OnConflict; //Field offset: 0x38
	[CompilerGenerated]
	private Action<LoginSourceType, IAuthProvider, LoginErrorType> OnError; //Field offset: 0x40
	[CompilerGenerated]
	private Action OnPreloaderShow; //Field offset: 0x48
	[CompilerGenerated]
	private Action OnPreloaderHide; //Field offset: 0x50
	[CompilerGenerated]
	private NetworkResultLogin <LoginResult>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IAuthProvider <LoginProvider>k__BackingField; //Field offset: 0x60

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 0, 1, 1})]
	public override event Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> OnConflict
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<LoginSourceType, IAuthProvider, LoginErrorType> OnError
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<LoginSourceType, IAuthProvider> OnLogin
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<LoginSourceType, IAuthProvider> OnLogout
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnPreloaderHide
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnPreloaderShow
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private static LoginProviderType CrossProvider
	{
		private get { } //Length: 32
	}

	[Nullable(2)]
	public private override LoadBalancerSession LoadBalancerSession
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	public override IAuthProvider LoginProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override NetworkResultLogin LoginResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static LoginProviderType SecondProvider
	{
		private get { } //Length: 52
	}

	public FeatureLogin() { }

	[CompilerGenerated]
	private void <TryShowLoginButton>g__LoginAction|50_0() { }

	[CompilerGenerated]
	public override void add_OnConflict(Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> value) { }

	[CompilerGenerated]
	public override void add_OnError(Action<LoginSourceType, IAuthProvider, LoginErrorType> value) { }

	[CompilerGenerated]
	public override void add_OnLogin(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public override void add_OnLogout(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public override void add_OnPreloaderHide(Action value) { }

	[CompilerGenerated]
	public override void add_OnPreloaderShow(Action value) { }

	public override void Cancel(LoginProviderType type) { }

	[AsyncStateMachine(typeof(<CheckPlayFab>d__62))]
	private UniTask CheckPlayFab(NetworkContext context, AuthProvider providerMain, string authToken, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CheckPlayFab>d__43))]
	public UniTask CheckPlayFab(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CreateEmptyPlayFabLink>d__63))]
	private static UniTask CreateEmptyPlayFabLink(NetworkContext nakamaContext, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<CreateNewAccount>d__49))]
	public override UniTask CreateNewAccount(CancellationToken cancellationToken) { }

	private void DeleteSaveDataFolder() { }

	private static LoginProviderType get_CrossProvider() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override LoadBalancerSession get_LoadBalancerSession() { }

	[CompilerGenerated]
	public override IAuthProvider get_LoginProvider() { }

	[CompilerGenerated]
	public override NetworkResultLogin get_LoginResult() { }

	private static LoginProviderType get_SecondProvider() { }

	public override UniTask<String> GetDeviceId(CancellationToken cancellationToken) { }

	public override void HideLoginButton() { }

	internal void InvokeOnConflict(LoginSourceType type, ValueTuple<IAuthProvider, NetworkContext> current, ValueTuple<IAuthProvider, NetworkContext> alternative) { }

	internal void InvokeOnError(LoginSourceType type, IAuthProvider provider, LoginErrorType errorType) { }

	public void InvokeOnLogin(IEventBase eventBase) { }

	public void InvokeOnLogout(LoginSourceType sourceType, IAuthProvider providerType) { }

	internal void InvokeOnPreloaderHide() { }

	public void InvokeOnPreloaderShow() { }

	public override bool IsLinked(LoginProviderType providerType) { }

	[AsyncStateMachine(typeof(<Link>d__47))]
	public override UniTask Link(LoginProviderType type, LoginSourceType source, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Login>d__42))]
	[NullableContext(2)]
	public override UniTask<NetworkResultLogin> Login(LoadBalancerSession loadBalancerSession, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<LoginNakama>d__41))]
	public override UniTask<NetworkRequestBase2`1<NetworkResultLogin>> LoginNakama(CancellationToken token) { }

	private void LoginSuccess(IAuthProvider provider, NetworkResultLogin resultLogin) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<OnLoading>d__60))]
	public override UniTask OnLoading(CancellationToken cancellationToken) { }

	private void Reconnect() { }

	[AsyncStateMachine(typeof(<RelinkAuth>d__44))]
	private static UniTask RelinkAuth(LoginProviderType providerType, string token, NetworkContext contextFrom, NetworkContext contextTo, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	public override void remove_OnConflict(Action<LoginSourceType, ValueTuple`2<IAuthProvider, NetworkContext>, ValueTuple`2<IAuthProvider, NetworkContext>> value) { }

	[CompilerGenerated]
	public override void remove_OnError(Action<LoginSourceType, IAuthProvider, LoginErrorType> value) { }

	[CompilerGenerated]
	public override void remove_OnLogin(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public override void remove_OnLogout(Action<LoginSourceType, IAuthProvider> value) { }

	[CompilerGenerated]
	public override void remove_OnPreloaderHide(Action value) { }

	[CompilerGenerated]
	public override void remove_OnPreloaderShow(Action value) { }

	[AsyncStateMachine(typeof(<Select>d__45))]
	public override UniTask Select(LoginSourceType source, ValueTuple<IAuthProvider, NetworkContext> selected, ValueTuple<IAuthProvider, NetworkContext> rejected, CancellationToken cancellationToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_LoadBalancerSession(LoadBalancerSession value) { }

	[CompilerGenerated]
	protected void set_LoginProvider(IAuthProvider value) { }

	[CompilerGenerated]
	protected void set_LoginResult(NetworkResultLogin value) { }

	[AsyncStateMachine(typeof(<TryLinkCurrentDeviceId>d__61))]
	private UniTask TryLinkCurrentDeviceId(IAuthProvider provider, NetworkContext context, CancellationToken cancellationToken) { }

	public override void TryShowLoginButton() { }

	[AsyncStateMachine(typeof(<UnLink>d__48))]
	public override UniTask UnLink(LoginProviderType providerType, CancellationToken cancellationToken) { }

}

