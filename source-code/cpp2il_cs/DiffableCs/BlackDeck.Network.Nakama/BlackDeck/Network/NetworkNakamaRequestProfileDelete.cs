namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestProfileDelete : NetworkNakamaRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IApiAccountDevice, Boolean> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Send>b__1_0(IApiAccountDevice device) { }

	}

	[CompilerGenerated]
	private struct <Send>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestProfileDelete <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private IClient <client>5__2; //Field offset: 0x28
		[Nullable(0)]
		private ISession <session>5__3; //Field offset: 0x30
		[Nullable(0)]
		private IApiAccount <account>5__4; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<IApiAccount> <>u__1; //Field offset: 0x40
		private TaskAwaiter <>u__2; //Field offset: 0x48
		[Nullable(0)]
		private TaskAwaiter<IApiRpc> <>u__3; //Field offset: 0x50
		[Nullable(0)]
		private IEnumerator<IApiAccountDevice> <>7__wrap4; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestProfileDelete(NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__1))]
	public virtual UniTask Send(CancellationToken cancellationToken) { }

}

