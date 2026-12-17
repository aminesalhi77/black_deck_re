namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkNakamaConfigsGetStartup : NetworkNakamaRequestNoContext<NetworkResultConfigsGetStartup>
{
	[CompilerGenerated]
	private struct <Send>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaConfigsGetStartup <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private SayKitNetworkConfig <settings>5__2; //Field offset: 0x28
		private int <count>5__3; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendRequest>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaConfigsGetStartup <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public SayKitNetworkConfig settings; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private string <json>5__2; //Field offset: 0x30
		[Nullable(0)]
		private UnityWebRequest <request>5__3; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UnityWebRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly NetworkParametersBase <Parameters>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private readonly LoadBalancerSession <LoadBalancerSession>k__BackingField; //Field offset: 0x40

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	[Nullable(2)]
	private LoadBalancerSession LoadBalancerSession
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private get { } //Length: 8
	}

	private NetworkParametersBase Parameters
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public NetworkNakamaConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private LoadBalancerSession get_LoadBalancerSession() { }

	[CompilerGenerated]
	private NetworkParametersBase get_Parameters() { }

	[AsyncStateMachine(typeof(<Send>d__9))]
	public virtual UniTask Send(CancellationToken token) { }

	[AsyncStateMachine(typeof(<SendRequest>d__10))]
	private UniTask SendRequest(SayKitNetworkConfig settings, CancellationToken token) { }

}

