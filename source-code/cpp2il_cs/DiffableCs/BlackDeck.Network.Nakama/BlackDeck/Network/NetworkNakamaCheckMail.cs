namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaCheckMail : NetworkNakamaRequest<NetworkMailResponse>
{
	[CompilerGenerated]
	private struct <Send>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaCheckMail <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private NetworkMailResponse <result>5__2; //Field offset: 0x28
		private int <limit>5__3; //Field offset: 0x30
		private float <time>5__4; //Field offset: 0x34
		[Nullable(0)]
		private TaskAwaiter<IApiNotificationList> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkNakamaCheckMail(NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	[AsyncStateMachine(typeof(<Send>d__1))]
	public virtual UniTask Send(CancellationToken token) { }

}

