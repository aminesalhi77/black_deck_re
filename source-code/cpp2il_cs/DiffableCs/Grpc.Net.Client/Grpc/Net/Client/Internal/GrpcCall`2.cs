namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class GrpcCall : GrpcCall, IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TRequest, TResponse> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Action<Object, CancellationToken> <>9__78_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(2)]
		internal void <RegisterCancellation>b__78_0(object state, CancellationToken ct) { }

	}

	[CompilerGenerated]
	private struct <GetResponseHeadersCoreAsync>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Metadata> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		private HttpResponseMessage <httpResponse>5__2; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Status> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadCredentials>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x0
		[Nullable(0)]
		private DefaultCallCredentialsConfigurator <configurator>5__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<CallCredentials> <>7__wrap2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadMessageAsync>d__98 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncValueTaskMethodBuilder<TResponse> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Stream responseStream; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public string grpcEncoding; //Field offset: 0x0
		public bool singleMessage; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredValueTaskAwaiter<TResponse> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RunCall>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public GrpcCall<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x0
		public Nullable<TimeSpan> timeout; //Field offset: 0x0
		[Nullable(0)]
		private IDisposable <>7__wrap1; //Field offset: 0x0
		private bool <diagnosticSourceEnabled>5__3; //Field offset: 0x0
		[Nullable(0)]
		private Activity <activity>5__4; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__2; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Stream> <>u__3; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredValueTaskAwaiter<TResponse> <>u__4; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Status> <>u__5; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CancellationTokenSource _callCts; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private HttpContentClientStreamWriter<TRequest, TResponse> <ClientStreamWriter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <MessagesRead>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <MessagesWritten>k__BackingField; //Field offset: 0x0
	[Nullable(2)]
	private TRequest _request; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private TaskCompletionSource<TResponse> _responseTcs; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Method<TRequest, TResponse> <Method>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Disposed>k__BackingField; //Field offset: 0x0
	private Nullable<CancellationTokenRegistration> _ctsRegistration; //Field offset: 0x0
	private DateTime _deadline; //Field offset: 0x0
	[Nullable(2)]
	private Timer _deadlineTimer; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Task<Metadata> _responseHeadersTask; //Field offset: 0x0
	private readonly int _attemptCount; //Field offset: 0x0
	private readonly GrpcMethodInfo _grpcMethodInfo; //Field offset: 0x0
	private readonly TaskCompletionSource<Status> _callTcs; //Field offset: 0x0
	private readonly TaskCompletionSource<HttpResponseMessage> _httpResponseTcs; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private HttpContentClientStreamReader<TRequest, TResponse> <ClientStreamReader>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private object <CallWrapper>k__BackingField; //Field offset: 0x0

	public virtual Task<Status> CallTask
	{
		 get { } //Length: 72
	}

	[Nullable(2)]
	public override object CallWrapper
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
	}

	public virtual CancellationToken CancellationToken
	{
		 get { } //Length: 28
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public HttpContentClientStreamReader<TRequest, TResponse> ClientStreamReader
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public HttpContentClientStreamWriter<TRequest, TResponse> ClientStreamWriter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool Disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal Task<HttpResponseMessage> HttpResponseTask
	{
		internal get { } //Length: 72
	}

	public private override int MessagesRead
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int MessagesWritten
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Method<TRequest, TResponse> Method
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual Type RequestType
	{
		 get { } //Length: 100
	}

	public GrpcCall`2(Method<TRequest, TResponse> method, GrpcMethodInfo grpcMethodInfo, CallOptions options, GrpcChannel channel, int attemptCount, bool forceAsyncHttpResponse) { }

	[CompilerGenerated]
	private Task <CreatePushUnaryContent>g__WriteAsync|60_0(TRequest request, Stream stream) { }

	private void CancelCall(Status status) { }

	private void CancelCallFromCancellationToken(CancellationToken cancellationToken) { }

	private void Cleanup(Status status) { }

	private HttpRequestMessage CreateHttpRequestMessage(Nullable<TimeSpan> timeout) { }

	private HttpContent CreatePushUnaryContent(TRequest request) { }

	private void DeadlineExceeded() { }

	[NullableContext(2)]
	private void DeadlineExceededCallback(object state) { }

	public override void Dispose() { }

	public Exception EnsureUserCancellationTokenReported(Exception ex, CancellationToken cancellationToken) { }

	private bool FinishCall(HttpRequestMessage request, bool diagnosticSourceEnabled, Activity activity, Status status) { }

	private void FinishResponseAndCleanUp(Status status) { }

	public virtual Task<Status> get_CallTask() { }

	public virtual CancellationToken get_CancellationToken() { }

	[CompilerGenerated]
	public HttpContentClientStreamReader<TRequest, TResponse> get_ClientStreamReader() { }

	[CompilerGenerated]
	public HttpContentClientStreamWriter<TRequest, TResponse> get_ClientStreamWriter() { }

	[CompilerGenerated]
	public override bool get_Disposed() { }

	internal Task<HttpResponseMessage> get_HttpResponseTask() { }

	[CompilerGenerated]
	public override int get_MessagesRead() { }

	[CompilerGenerated]
	public int get_MessagesWritten() { }

	[CompilerGenerated]
	public Method<TRequest, TResponse> get_Method() { }

	public virtual Type get_RequestType() { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	public override Task<TResponse> GetResponseAsync() { }

	public override Task<Metadata> GetResponseHeadersAsync() { }

	[AsyncStateMachine(typeof(<GetResponseHeadersCoreAsync>d__72))]
	private Task<Metadata> GetResponseHeadersCoreAsync() { }

	public override Status GetStatus() { }

	private Nullable<TimeSpan> GetTimeout() { }

	public override Metadata GetTrailers() { }

	private ValueTuple<Boolean, Activity> InitializeCall(HttpRequestMessage request, Nullable<TimeSpan> timeout) { }

	private bool IsCancellationOrDeadlineException(Exception ex) { }

	private bool IsDeadlineExceededUnsynchronized() { }

	[AsyncStateMachine(typeof(<ReadCredentials>d__90))]
	private Task ReadCredentials(HttpRequestMessage request) { }

	[AsyncStateMachine(typeof(<ReadMessageAsync>d__98))]
	internal ValueTask<TResponse> ReadMessageAsync(Stream responseStream, string grpcEncoding, bool singleMessage, CancellationToken cancellationToken) { }

	private CancellationTokenRegistration RegisterCancellation(CancellationToken cancellationToken) { }

	internal bool ResolveException(string summary, Exception ex, out Nullable<Status>& status, out Exception resolvedException) { }

	[AsyncStateMachine(typeof(<RunCall>d__82))]
	private Task RunCall(HttpRequestMessage request, Nullable<TimeSpan> timeout) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_CallWrapper(object value) { }

	[CompilerGenerated]
	private void set_Disposed(bool value) { }

	[CompilerGenerated]
	private void set_MessagesRead(int value) { }

	[CompilerGenerated]
	private void set_MessagesWritten(int value) { }

	private void SetFailedResult(Status status) { }

	private void SetMessageContent(HttpContent content, HttpRequestMessage message) { }

	[NullableContext(2)]
	internal IDisposable StartScope() { }

	public override void StartUnary(TRequest request) { }

	internal void StartUnaryCore(HttpContent content) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ValidateDeadline(Nullable<DateTime> deadline) { }

	private static void WriteDiagnosticEvent(DiagnosticSource diagnosticSource, string name, TValue value) { }

	internal Task WriteMessageAsync(Stream stream, ReadOnlyMemory<Byte> message, CancellationToken cancellationToken) { }

	internal Task WriteMessageAsync(Stream stream, TRequest message, CallOptions callOptions) { }

}

