namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal class RequestContext : IDisposable
{
	[CompilerGenerated]
	private struct <RunReadRequestLoopAsync>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public RequestContext <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private ConfiguredValueTaskAwaiter<ReadResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Pipe _pipe; //Field offset: 0x10
	private readonly CancellationTokenSource _cancellationTokenSource; //Field offset: 0x18
	private readonly int _requestSequence; //Field offset: 0x20
	private readonly object _handleLock; //Field offset: 0x28
	private readonly ManualResetEventSlim _fullyCompleted; //Field offset: 0x30
	private readonly bool _hasRequestContextHandleRef; //Field offset: 0x38
	private GCHandle _handle; //Field offset: 0x40
	private bool _handleReleased; //Field offset: 0x48
	internal YahaContextSafeHandle _ctxHandle; //Field offset: 0x50
	internal YahaRequestContextSafeHandle _requestContextHandle; //Field offset: 0x58
	private bool _requestBodyCompleted; //Field offset: 0x60
	[Nullable(2)]
	private Task _readRequestTask; //Field offset: 0x68
	private ResponseContext _response; //Field offset: 0x70

	public IntPtr Handle
	{
		 get { } //Length: 12
	}

	public int RequestSequence
	{
		 get { } //Length: 8
	}

	public ResponseContext Response
	{
		 get { } //Length: 8
	}

	public PipeWriter Writer
	{
		 get { } //Length: 28
	}

	internal RequestContext(YahaContextSafeHandle ctx, YahaRequestContextSafeHandle requestContext, HttpRequestMessage requestMessage, int requestSequence, PipeOptions responsePipeOptions, CancellationToken cancellationToken) { }

	public void Allocate() { }

	public void Complete() { }

	public void CompleteAsFailed(string errorMessage, uint h2ErrorCode) { }

	private void Dispose(bool disposing) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public static RequestContext FromHandle(IntPtr handle) { }

	public IntPtr get_Handle() { }

	public int get_RequestSequence() { }

	public ResponseContext get_Response() { }

	public PipeWriter get_Writer() { }

	public void Release() { }

	[AsyncStateMachine(typeof(<RunReadRequestLoopAsync>d__26))]
	private Task RunReadRequestLoopAsync(CancellationToken cancellationToken) { }

	internal void Start(bool hasBody) { }

	public bool TryAbort() { }

	[NullableContext(2)]
	private void TryCompleteBody(Exception exception = null) { }

	private void TryReleaseNativeHandles() { }

	[NullableContext(0)]
	private bool TryWriteBody(Span<Byte> data) { }

	[NullableContext(0)]
	private void WriteBody(Span<Byte> data) { }

}

