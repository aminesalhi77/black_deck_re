namespace Sentry.Unity.Android;

[Nullable(0)]
[NullableContext(1)]
internal class JniExecutor : IJniExecutor, IDisposable
{
	private static readonly TimeSpan DefaultTimeout; //Field offset: 0x0
	private readonly CancellationTokenSource _shutdownSource; //Field offset: 0x10
	private readonly AutoResetEvent _taskEvent; //Field offset: 0x18
	[Nullable(2)]
	private readonly IDiagnosticLogger _logger; //Field offset: 0x20
	private Delegate _currentTask; //Field offset: 0x28
	[Nullable(2)]
	private TaskCompletionSource<Object> _taskCompletionSource; //Field offset: 0x30
	private readonly object _lock; //Field offset: 0x38
	private bool _isDisposed; //Field offset: 0x40
	[Nullable(2)]
	private Thread _workerThread; //Field offset: 0x48

	private static JniExecutor() { }

	[NullableContext(2)]
	public JniExecutor(IDiagnosticLogger logger) { }

	public override void Dispose() { }

	private void DoWork() { }

	[NullableContext(2)]
	public override TResult Run(Func<TResult> jniOperation, Nullable<TimeSpan> timeout = null) { }

	public override void Run(Action jniOperation, Nullable<TimeSpan> timeout = null) { }

}

