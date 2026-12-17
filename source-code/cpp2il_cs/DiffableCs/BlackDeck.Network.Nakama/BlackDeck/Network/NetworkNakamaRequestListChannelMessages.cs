namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestListChannelMessages : NetworkNakamaRequest<NetworkResultListChannelMessages>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NetworkEventType <.ctor>b__4_0() { }

	}

	[CompilerGenerated]
	private struct <Send>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestListChannelMessages <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private TaskAwaiter<IApiChannelMessageList> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _channelId; //Field offset: 0x40
	private readonly int _limit; //Field offset: 0x48
	private readonly bool _forward; //Field offset: 0x4C
	private readonly string _cursor; //Field offset: 0x50

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__5))]
	public virtual UniTask Send(CancellationToken token) { }

}

