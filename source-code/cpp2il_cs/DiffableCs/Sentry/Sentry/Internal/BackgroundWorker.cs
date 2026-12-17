namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class BackgroundWorker : IBackgroundWorker, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public TaskCompletionSource<Boolean> completionSource; //Field offset: 0x10
		public int counter; //Field offset: 0x18
		public int depth; //Field offset: 0x1C
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <DoFlushAsync>b__0() { }

		internal void <DoFlushAsync>g__EventFlushedCallback|1(object _, EventArgs __) { }

	}

	[CompilerGenerated]
	private struct <DoFlushAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass22_0 <>8__1; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DoWorkAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private CancellationTokenSource <shutdownTimeout>5__2; //Field offset: 0x28
		private bool <shutdownRequested>5__3; //Field offset: 0x30
		[Nullable(0)]
		private Envelope <envelope>5__4; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		private Nullable<SentryId> <eventId>5__5; //Field offset: 0x50
		[Nullable(0)]
		private Envelope <_>5__6; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public TimeSpan timeout; //Field offset: 0x28
		[Nullable(0)]
		private CancellationTokenSource <timeoutSource>5__2; //Field offset: 0x30
		[Nullable(0)]
		private CancellationTokenSource <timeoutWithShutdown>5__3; //Field offset: 0x38
		[Nullable(0)]
		private object <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48
		[Nullable(0)]
		private Stopwatch <stopwatch>5__6; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendFinalClientReportAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BackgroundWorker <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private Envelope <envelope>5__2; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ITransport _transport; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	private readonly ConcurrentQueueLite<Envelope> _queue; //Field offset: 0x20
	private readonly int _maxItems; //Field offset: 0x28
	private readonly CancellationTokenSource _shutdownSource; //Field offset: 0x30
	private readonly SemaphoreSlim _queuedEnvelopeSemaphore; //Field offset: 0x38
	private bool _disposed; //Field offset: 0x40
	private int _currentItems; //Field offset: 0x44
	[CompilerGenerated]
	[Nullable(2)]
	private EventHandler OnFlushObjectReceived; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Task <WorkerTask>k__BackingField; //Field offset: 0x50

	[Nullable(2)]
	internal event EventHandler OnFlushObjectReceived
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		internal remove { } //Length: 156
	}

	public override int QueuedItems
	{
		 get { } //Length: 80
	}

	internal Task WorkerTask
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public BackgroundWorker(ITransport transport, SentryOptions options, CancellationTokenSource shutdownSource = null, ConcurrentQueueLite<Envelope> queue = null) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void add_OnFlushObjectReceived(EventHandler value) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<DoFlushAsync>d__22))]
	private Task DoFlushAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<DoWorkAsync>d__20))]
	private Task DoWorkAsync() { }

	public override bool EnqueueEnvelope(Envelope envelope) { }

	public bool EnqueueEnvelope(Envelope envelope, bool process) { }

	[AsyncStateMachine(typeof(<FlushAsync>d__21))]
	public override Task FlushAsync(TimeSpan timeout) { }

	public override int get_QueuedItems() { }

	[CompilerGenerated]
	internal Task get_WorkerTask() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void remove_OnFlushObjectReceived(EventHandler value) { }

	[AsyncStateMachine(typeof(<SendFinalClientReportAsync>d__23))]
	private Task SendFinalClientReportAsync(CancellationToken cancellationToken) { }

}

