namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class CachingTransport : ITransport, IDisposable
{
	[CompilerGenerated]
	private struct <CachedTransportBackgroundTaskAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private object <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DisposeAsync>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InnerProcessCacheAsync>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		public CancellationToken cancellation; //Field offset: 0x28
		[Nullable(0)]
		public string file; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38
		[Nullable(0)]
		private Stream <>7__wrap1; //Field offset: 0x48
		[Nullable(0)]
		private Envelope <envelope>5__3; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<Envelope> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessCacheAsync>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		public CancellationToken cancellation; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendEnvelopeAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ClientReport <clientReport>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StoreToCacheAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private string <envelopeFilePath>5__2; //Field offset: 0x38
		[Nullable(0)]
		private IDisposable <lockClaim>5__3; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<IDisposable> <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private Stream <>7__wrap3; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryPrepareNextCacheFileAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CachingTransport <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<IDisposable> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ITransport _innerTransport; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	private readonly bool _failStorage; //Field offset: 0x20
	private readonly string _isolatedCacheDirectoryPath; //Field offset: 0x28
	private readonly int _keepCount; //Field offset: 0x30
	private readonly string _processingDirectoryPath; //Field offset: 0x38
	private readonly Signal _workerSignal; //Field offset: 0x40
	private readonly Signal _processingSignal; //Field offset: 0x48
	private readonly SentryLock _cacheDirectoryLock; //Field offset: 0x50
	private readonly CancellationTokenSource _workerCts; //Field offset: 0x58
	private Task _worker; //Field offset: 0x60
	[Nullable(2)]
	private ManualResetEventSlim _initCacheResetEvent; //Field offset: 0x68
	[Nullable(2)]
	private ManualResetEventSlim _preInitCacheResetEvent; //Field offset: 0x70
	private readonly IFileSystem _fileSystem; //Field offset: 0x78

	private CachingTransport(ITransport innerTransport, SentryOptions options, bool failStorage) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private DateTimeOffset <GetCacheFilePaths>b__24_0(string f) { }

	[AsyncStateMachine(typeof(<CachedTransportBackgroundTaskAsync>d__21))]
	private Task CachedTransportBackgroundTaskAsync() { }

	public static CachingTransport Create(ITransport innerTransport, SentryOptions options, bool startWorker = true, bool failStorage = false) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__36))]
	public ValueTask DisposeAsync() { }

	private void EnsureFreeSpaceInCache() { }

	public Task FlushAsync(CancellationToken cancellationToken = null) { }

	private IEnumerable<String> GetCacheFilePaths() { }

	private void Initialize(bool startWorker) { }

	[AsyncStateMachine(typeof(<InnerProcessCacheAsync>d__28))]
	private Task InnerProcessCacheAsync(string file, CancellationToken cancellation) { }

	private static bool IsNetworkUnavailableError(Exception exception) { }

	private static bool IsRejectedByServer(Exception ex) { }

	private void LogFailureWithDiscard(string file, Exception ex) { }

	private void MoveUnprocessedFilesBackToCache() { }

	[AsyncStateMachine(typeof(<ProcessCacheAsync>d__25))]
	private Task ProcessCacheAsync(CancellationToken cancellation) { }

	[AsyncStateMachine(typeof(<SendEnvelopeAsync>d__33))]
	public override Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

	public Task StopWorkerAsync() { }

	[AsyncStateMachine(typeof(<StoreToCacheAsync>d__31))]
	private Task StoreToCacheAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<TryPrepareNextCacheFileAsync>d__30))]
	private Task<String> TryPrepareNextCacheFileAsync(CancellationToken cancellationToken = null) { }

}

