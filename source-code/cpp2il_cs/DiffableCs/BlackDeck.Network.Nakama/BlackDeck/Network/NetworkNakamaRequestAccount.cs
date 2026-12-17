namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestAccount : NetworkNakamaRequest<NetworkResultAccountInfo>
{
	[CompilerGenerated]
	private struct <Send>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestAccount <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IClient <client>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ISession <session>5__3; //Field offset: 0x30
		[Nullable(0)]
		private IApiAccount <account>5__4; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<IApiAccount> <>u__1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Awaiter<JObject> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestAccount(NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__1))]
	public virtual UniTask Send(CancellationToken token) { }

}

