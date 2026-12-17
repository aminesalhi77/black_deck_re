namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LoadBalancerSession
{
	[CompilerGenerated]
	private struct <Create>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<LoadBalancerSession> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private LoadBalancerSession <loadBalancerSession>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Update>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LoadBalancerSession <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private SayKitNetworkConfig <settings>5__2; //Field offset: 0x28
		private int <i>5__3; //Field offset: 0x30
		[Nullable(0)]
		private UnityWebRequest <request>5__4; //Field offset: 0x38
		[Nullable(0)]
		private object <>7__wrap4; //Field offset: 0x40
		private int <>7__wrap5; //Field offset: 0x48
		[Nullable(0)]
		private Awaiter<UnityWebRequest> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string HEADER_KEY = "load-balancer-session-id"; //Field offset: 0x0
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10

	public private string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private LoadBalancerSession() { }

	[AsyncStateMachine(typeof(<Create>d__7))]
	public static UniTask<LoadBalancerSession> Create(CancellationToken token) { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[AsyncStateMachine(typeof(<Update>d__6))]
	public override UniTask Update(CancellationToken cancellationToken) { }

}

