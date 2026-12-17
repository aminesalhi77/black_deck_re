namespace BlackDeck.Features;

internal sealed class AuthProviderFacebook : AuthProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskError; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<ILoginResult> taskSuccess; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <Auth>b__0() { }

		internal void <Auth>b__1(ILoginResult loginResult) { }

	}

	[CompilerGenerated]
	private struct <Auth>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public AuthProviderFacebook <>4__this; //Field offset: 0x20
		public bool force; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"winArgumentIndex", "result1", "result2"})]
		private Awaiter<ValueTuple<Int32, ILoginResult, NetworkError>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetToken>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public AuthProviderFacebook <>4__this; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Init>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public AuthProviderFacebook <>4__this; //Field offset: 0x28
		public bool force; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _isInit; //Field offset: 0x28
	private bool _isAuth; //Field offset: 0x29
	[Nullable(1)]
	private string _token; //Field offset: 0x30

	public virtual bool IsAuth
	{
		 get { } //Length: 8
	}

	public virtual bool IsInit
	{
		 get { } //Length: 8
	}

	public virtual LoginProviderType Type
	{
		 get { } //Length: 8
	}

	public AuthProviderFacebook() { }

	[AsyncStateMachine(typeof(<Auth>d__11))]
	public virtual UniTask Auth(bool force, CancellationToken token) { }

	public virtual bool get_IsAuth() { }

	public virtual bool get_IsInit() { }

	public virtual LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<GetToken>d__6))]
	public virtual UniTask<String> GetToken(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Init>d__10))]
	public virtual void Init(bool force) { }

	internal virtual void Logout() { }

}

