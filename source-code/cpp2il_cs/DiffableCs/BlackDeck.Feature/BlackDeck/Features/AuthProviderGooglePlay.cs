namespace BlackDeck.Features;

internal sealed class AuthProviderGooglePlay : AuthProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskError; //Field offset: 0x10
		public CancellationToken cancellationToken; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<String> taskSuccess; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<String> <>9__2; //Field offset: 0x28

		public <>c__DisplayClass10_0() { }

		internal void <GetToken>b__0() { }

		internal void <GetToken>b__1(bool success) { }

		[NullableContext(1)]
		internal void <GetToken>b__2(string code) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskError; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		public UniTaskCompletionSource<SignInStatus> taskSuccess; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <Auth>b__0() { }

		internal void <Auth>b__1(bool success) { }

		internal void <Auth>b__2(SignInStatus status) { }

	}

	[CompilerGenerated]
	private struct <Auth>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public AuthProviderGooglePlay <>4__this; //Field offset: 0x20
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"winArgumentIndex", "result1", "result2"})]
		private Awaiter<ValueTuple<Int32, SignInStatus, NetworkError>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetToken>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public AuthProviderGooglePlay <>4__this; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"winArgumentIndex", "result1", "result2"})]
		private Awaiter<ValueTuple<Int32, String, NetworkError>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Init>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public AuthProviderGooglePlay <>4__this; //Field offset: 0x28
		public bool force; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _isInit; //Field offset: 0x28
	private bool _isAuth; //Field offset: 0x29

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

	public AuthProviderGooglePlay() { }

	[AsyncStateMachine(typeof(<Auth>d__9))]
	public virtual UniTask Auth(bool force, CancellationToken token) { }

	public virtual bool get_IsAuth() { }

	public virtual bool get_IsInit() { }

	public virtual LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<GetToken>d__10))]
	public virtual UniTask<String> GetToken(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Init>d__8))]
	public virtual void Init(bool force) { }

	internal virtual void Logout() { }

}

