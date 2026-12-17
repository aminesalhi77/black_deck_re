namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaRequestRpc : NetworkNakamaRequest<TResult>
{
	[CompilerGenerated]
	private struct <Send>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public NetworkNakamaRequestRpc<TResult> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		private SayKitNetworkConfig <settings>5__2; //Field offset: 0x0
		private bool <isSuccess>5__3; //Field offset: 0x0
		[Nullable(0)]
		private IApiRpc <response>5__4; //Field offset: 0x0
		[Nullable(0)]
		private TResult <result>5__5; //Field offset: 0x0
		[Nullable(0)]
		private TaskAwaiter<IApiRpc> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private String[] <split>5__6; //Field offset: 0x0
		private Awaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly NetworkParametersBase <Parameters>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <RpcName>k__BackingField; //Field offset: 0x0

	public virtual string AnalyticsName
	{
		 get { } //Length: 76
	}

	public virtual bool IsCheck
	{
		 get { } //Length: 76
	}

	private NetworkParametersBase Parameters
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	private string RpcName
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public NetworkNakamaRequestRpc`1(string rpcName, NetworkParametersBase parameters, NetworkNakamaContext context) { }

	public virtual string get_AnalyticsName() { }

	public virtual bool get_IsCheck() { }

	[CompilerGenerated]
	private NetworkParametersBase get_Parameters() { }

	[CompilerGenerated]
	private string get_RpcName() { }

	protected virtual void Retry(int retryNumber, Retry retryInfo) { }

	[AsyncStateMachine(typeof(<Send>d__9))]
	public virtual UniTask Send(CancellationToken token) { }

}

