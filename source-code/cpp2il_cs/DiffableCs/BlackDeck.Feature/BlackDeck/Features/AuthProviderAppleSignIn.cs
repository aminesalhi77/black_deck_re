namespace BlackDeck.Features;

internal sealed class AuthProviderAppleSignIn : AuthProvider
{
	[CompilerGenerated]
	private struct <Auth>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AuthProviderAppleSignIn <>4__this; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetToken>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public AuthProviderAppleSignIn <>4__this; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Init>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public AuthProviderAppleSignIn <>4__this; //Field offset: 0x28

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

	public AuthProviderAppleSignIn() { }

	[AsyncStateMachine(typeof(<Auth>d__11))]
	public virtual UniTask Auth(bool force, CancellationToken cancellationToken) { }

	public virtual bool get_IsAuth() { }

	public virtual bool get_IsInit() { }

	public virtual LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<GetToken>d__12))]
	public virtual UniTask<String> GetToken(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Init>d__9))]
	public virtual void Init(bool force) { }

	internal virtual void Logout() { }

}

