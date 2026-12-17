namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestLink : NetworkNakamaRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private struct <Send>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestLink <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IClient <client>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ISession <session>5__3; //Field offset: 0x30
		[Nullable(0)]
		private IApiAccount <account>5__4; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40
		[Nullable(0)]
		private TaskAwaiter<IApiAccount> <>u__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Awaiter<JObject> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private LoginProviderType <Type>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x48

	public virtual string AnalyticsName
	{
		 get { } //Length: 132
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

	public NetworkNakamaRequestLink(LoginProviderType type, string token, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public LoginProviderType get_Type() { }

	[AsyncStateMachine(typeof(<Send>d__9))]
	public virtual UniTask Send(CancellationToken token) { }

	[CompilerGenerated]
	private void set_Token(string value) { }

	[CompilerGenerated]
	private void set_Type(LoginProviderType value) { }

}

