namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkNakamaAdapterUnityWebRequestAdvance : IHttpAdapter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Send>b__7_0() { }

	}

	[CompilerGenerated]
	private struct <Send>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkNakamaAdapterUnityWebRequestAdvance <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, String> headers; //Field offset: 0x28
		[Nullable(0)]
		public string method; //Field offset: 0x30
		[Nullable(0)]
		public Uri uri; //Field offset: 0x38
		[Nullable(0)]
		public Byte[] body; //Field offset: 0x40
		public Nullable<CancellationToken> cancellationToken; //Field offset: 0x48
		[Nullable(0)]
		private UnityWebRequest <www>5__2; //Field offset: 0x58
		private CancellationToken <token>5__3; //Field offset: 0x60
		private DateTime <startTime>5__4; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UnityWebRequest> <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private sealed class LoggerUnity : ILogger
	{

		public LoggerUnity() { }

		public override void DebugFormat(string format, Object[] args) { }

		public override void ErrorFormat(string format, Object[] args) { }

		public override void InfoFormat(string format, Object[] args) { }

		public override void WarnFormat(string format, Object[] args) { }

	}

	private readonly INetworkTimeTracker _timeTracker; //Field offset: 0x10
	[Nullable(2)]
	private readonly LoadBalancerSession _loadBalancerSession; //Field offset: 0x18
	private readonly LoggerUnity _logger; //Field offset: 0x20

	public override ILogger Logger
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public override TransientExceptionDelegate TransientExceptionDelegate
	{
		 get { } //Length: 112
	}

	public NetworkNakamaAdapterUnityWebRequestAdvance(INetworkTimeTracker timeTracker, LoadBalancerSession loadBalancerSession) { }

	private static UnityWebRequest BuildRequest(string method, Uri uri, IDictionary<String, String> headers, Byte[] body) { }

	[NotNull]
	[Pure]
	private static ApiResponseException GenerateReport(UnityWebRequestException exception) { }

	[NotNull]
	[Pure]
	private static ApiResponseException GenerateReport(UnityWebRequest request, Exception requestException = null) { }

	[NotNull]
	[Pure]
	private static ApiResponseException GenerateTimeout() { }

	public override ILogger get_Logger() { }

	public override TransientExceptionDelegate get_TransientExceptionDelegate() { }

	private static string GetStepName(Uri uri) { }

	private static bool IsTransientException(Exception e) { }

	[AsyncStateMachine(typeof(<Send>d__7))]
	private UniTask<String> Send(string method, Uri uri, IDictionary<String, String> headers, Byte[] body, Nullable<CancellationToken> cancellationToken) { }

	public override Task<String> SendAsync(string method, Uri uri, IDictionary<String, String> headers, Byte[] body, int timeout = 3, Nullable<CancellationToken> cancellationToken = null) { }

	public override void set_Logger(ILogger value) { }

	private void TrackTime(Uri uri, DateTime startTime, HttpStatusCode code) { }

}

