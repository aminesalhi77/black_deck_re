namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestBackendLink : NetworkNakamaRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private struct <Send>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestBackendLink <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IClient <client>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ISession <session>5__3; //Field offset: 0x30
		[Nullable(0)]
		private IApiAccount <account>5__4; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<IApiAccount> <>u__3; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Awaiter<JObject> <>u__4; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <Delete>k__BackingField; //Field offset: 0x50

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	private bool Delete
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	private string Id
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	private string Token
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public NetworkNakamaRequestBackendLink(string id, string token, bool delete, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	private bool get_Delete() { }

	[CompilerGenerated]
	private string get_Id() { }

	[CompilerGenerated]
	private string get_Token() { }

	[AsyncStateMachine(typeof(<Send>d__10))]
	public virtual UniTask Send(CancellationToken token) { }

}

