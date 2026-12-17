namespace Grpc.Net.Client.Internal.Retry;

[Nullable(0)]
[NullableContext(1)]
internal abstract class RetryCallBase : IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TRequest, TResponse> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Object> <>9__78_0; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Object> <>9__97_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <.ctor>b__78_0(object state) { }

		[NullableContext(0)]
		internal void <RegisterRetryCancellationToken>b__97_0(object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(0)]
		public RetryCallBase<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public TRequest request; //Field offset: 0x0

		public <>c__DisplayClass86_0() { }

		internal void <StartUnary>b__0(GrpcCall<TRequest, TResponse> call) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_0
	{
		[Nullable(0)]
		public RetryCallBase<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public GrpcCall<TRequest, TResponse> call; //Field offset: 0x0

		public <>c__DisplayClass90_0() { }

		internal Task <CreatePushUnaryContent>g__WriteAsync|0(TRequest request, Stream stream) { }

	}

	[CompilerGenerated]
	private struct <GetResponseCoreAsync>d__80 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<TResponse> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public RetryCallBase<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private ConfiguredTaskAwaiter<IGrpcCall<TRequest, TResponse>> <>u__1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<TResponse> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetResponseHeadersCoreAsync>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Metadata> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public RetryCallBase<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		private ConfiguredTaskAwaiter<IGrpcCall<TRequest, TResponse>> <>u__1; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<Metadata> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteNewMessage>d__101 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public RetryCallBase<TRequest, TResponse> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public GrpcCall<TRequest, TResponse> call; //Field offset: 0x0
		public CallOptions callOptions; //Field offset: 0x0
		[Nullable(0)]
		public TRequest message; //Field offset: 0x0
		[Nullable(0)]
		public Stream writeStream; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TaskCompletionSource<IGrpcCall`2<TRequest, TResponse>> _commitedCallTcs; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private readonly List<ReadOnlyMemory`1<Byte>> <BufferedMessages>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <AttemptCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private object <CallWrapper>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Disposed>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <MessagesWritten>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly GrpcChannel <Channel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 2, 1, 1})]
	private TaskCompletionSource<IGrpcCall`2<TRequest, TResponse>> <NewActiveCallTcs>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CancellationTokenSource <CancellationTokenSource>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private long <CurrentCallBufferSize>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <MaxRetryAttempts>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Method<TRequest, TResponse> <Method>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <Lock>k__BackingField; //Field offset: 0x0
	internal Nullable<CancellationTokenRegistration> _ctsRegistration; //Field offset: 0x0
	private bool _commitStarted; //Field offset: 0x0
	[Nullable(2)]
	private TRequest _request; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Task<Metadata> _responseHeadersTask; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Task<TResponse> _responseTask; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CallOptions <Options>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <BufferedCurrentMessage>k__BackingField; //Field offset: 0x0

	protected private int AttemptCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected bool BufferedCurrentMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	protected List<ReadOnlyMemory`1<Byte>> BufferedMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override object CallWrapper
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	protected CancellationTokenSource CancellationTokenSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrpcChannel Channel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Task<IGrpcCall`2<TRequest, TResponse>> CommitedCallTask
	{
		 get { } //Length: 28
	}

	protected long CurrentCallBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private override bool Disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected object Lock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected int MaxRetryAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int MessagesRead
	{
		 get { } //Length: 228
	}

	public private int MessagesWritten
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected Method<TRequest, TResponse> Method
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 2, 1, 1})]
	protected TaskCompletionSource<IGrpcCall`2<TRequest, TResponse>> NewActiveCallTcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected CallOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	protected RetryCallBase`2(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options, string loggerName, int retryAttempts) { }

	protected void Cleanup(bool observeExceptions) { }

	internal void ClearRetryBuffer() { }

	protected void CommitCall(IGrpcCall<TRequest, TResponse> call, CommitReason commitReason) { }

	private HttpContent CreatePushUnaryContent(TRequest request, GrpcCall<TRequest, TResponse> call) { }

	protected StatusGrpcCall<TRequest, TResponse> CreateStatusCall(Status status) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected int get_AttemptCount() { }

	[CompilerGenerated]
	protected bool get_BufferedCurrentMessage() { }

	[CompilerGenerated]
	protected List<ReadOnlyMemory`1<Byte>> get_BufferedMessages() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override object get_CallWrapper() { }

	[CompilerGenerated]
	protected CancellationTokenSource get_CancellationTokenSource() { }

	[CompilerGenerated]
	public GrpcChannel get_Channel() { }

	public Task<IGrpcCall`2<TRequest, TResponse>> get_CommitedCallTask() { }

	[CompilerGenerated]
	protected long get_CurrentCallBufferSize() { }

	[CompilerGenerated]
	public override bool get_Disposed() { }

	[CompilerGenerated]
	protected object get_Lock() { }

	[CompilerGenerated]
	protected ILogger get_Logger() { }

	[CompilerGenerated]
	protected int get_MaxRetryAttempts() { }

	public override int get_MessagesRead() { }

	[CompilerGenerated]
	public int get_MessagesWritten() { }

	[CompilerGenerated]
	protected Method<TRequest, TResponse> get_Method() { }

	[CompilerGenerated]
	protected TaskCompletionSource<IGrpcCall`2<TRequest, TResponse>> get_NewActiveCallTcs() { }

	[CompilerGenerated]
	protected CallOptions get_Options() { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	public override Task<TResponse> GetResponseAsync() { }

	[AsyncStateMachine(typeof(<GetResponseCoreAsync>d__80))]
	private Task<TResponse> GetResponseCoreAsync() { }

	public override Task<Metadata> GetResponseHeadersAsync() { }

	[AsyncStateMachine(typeof(<GetResponseHeadersCoreAsync>d__82))]
	private Task<Metadata> GetResponseHeadersCoreAsync() { }

	[NullableContext(2)]
	protected Nullable<Int32> GetRetryPushback(HttpResponseMessage httpResponse) { }

	public override Status GetStatus() { }

	public override Metadata GetTrailers() { }

	protected void HandleUnexpectedError(Exception ex) { }

	protected bool HasClientStream() { }

	protected bool HasResponseStream() { }

	protected bool IsDeadlineExceeded() { }

	protected bool IsRetryThrottlingActive() { }

	protected override void OnCancellation() { }

	protected abstract void OnCommitCall(IGrpcCall<TRequest, TResponse> call) { }

	protected void OnStartingAttempt() { }

	protected CancellationTokenRegistration RegisterRetryCancellationToken(CancellationToken cancellationToken) { }

	protected void RetryAttemptCallFailure() { }

	protected void RetryAttemptCallSuccess() { }

	protected Byte[] SerializePayload(GrpcCall<TRequest, TResponse> call, CallOptions callOptions, TRequest request) { }

	[CompilerGenerated]
	private void set_AttemptCount(int value) { }

	[CompilerGenerated]
	protected void set_BufferedCurrentMessage(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_CallWrapper(object value) { }

	[CompilerGenerated]
	protected void set_CurrentCallBufferSize(long value) { }

	[CompilerGenerated]
	private void set_Disposed(bool value) { }

	[CompilerGenerated]
	private void set_MessagesWritten(int value) { }

	[CompilerGenerated]
	protected void set_NewActiveCallTcs(TaskCompletionSource<IGrpcCall`2<TRequest, TResponse>> value) { }

	protected void SetNewActiveCallUnsynchronized(IGrpcCall<TRequest, TResponse> call) { }

	protected abstract void StartCore(Action<GrpcCall`2<TRequest, TResponse>> startCallFunc) { }

	public override void StartUnary(TRequest request) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(0)]
	internal bool TryAddToRetryBuffer(ReadOnlyMemory<Byte> message) { }

	[AsyncStateMachine(typeof(<WriteNewMessage>d__101))]
	protected Task WriteNewMessage(GrpcCall<TRequest, TResponse> call, Stream writeStream, CallOptions callOptions, TRequest message) { }

}

