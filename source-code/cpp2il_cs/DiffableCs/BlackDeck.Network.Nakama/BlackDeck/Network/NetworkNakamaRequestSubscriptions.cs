namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestSubscriptions : NetworkNakamaRequest<NetworkResultSubscriptions>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NetworkEventType <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private struct <Send>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestSubscriptions <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private HashSet<String> <activeSubscriptions>5__2; //Field offset: 0x28
		[Nullable(0)]
		private TaskAwaiter<IApiSubscriptionList> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestSubscriptions(NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__1))]
	public virtual UniTask Send(CancellationToken token) { }

}

