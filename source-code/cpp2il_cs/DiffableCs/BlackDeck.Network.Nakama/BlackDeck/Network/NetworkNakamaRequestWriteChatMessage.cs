namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class NetworkNakamaRequestWriteChatMessage : NetworkNakamaRequest<NetworkResultWriteChatMessage>
{
	[CompilerGenerated]
	private struct <Send>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestWriteChatMessage <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private TaskAwaiter<IChannelMessageAck> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _channelId; //Field offset: 0x40
	private readonly string _message; //Field offset: 0x48
	private readonly int _type; //Field offset: 0x50
	private readonly int _protocol; //Field offset: 0x54

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestWriteChatMessage(string channelId, string message, int type, int protocol, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__5))]
	public virtual UniTask Send(CancellationToken token) { }

}

