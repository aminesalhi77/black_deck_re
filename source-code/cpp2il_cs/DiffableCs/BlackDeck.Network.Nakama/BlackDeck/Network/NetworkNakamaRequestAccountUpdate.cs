namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestAccountUpdate : NetworkNakamaRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private struct <Send>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaRequestAccountUpdate <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _displayName; //Field offset: 0x40
	private readonly string _avatarUrl; //Field offset: 0x48
	private readonly string _langTag; //Field offset: 0x50

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaRequestAccountUpdate(string displayName, string avatarUrl, string langTag, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__4))]
	public virtual UniTask Send(CancellationToken token) { }

}

