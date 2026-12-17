using System;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Unity.Android;

internal class JniExecutor : IJniExecutor, IDisposable
{
	private static readonly TimeSpan DefaultTimeout;

	private readonly CancellationTokenSource _shutdownSource;

	private readonly AutoResetEvent _taskEvent;

	private readonly IDiagnosticLogger? _logger;

	private Delegate _currentTask;

	private TaskCompletionSource<object?>? _taskCompletionSource;

	private readonly object _lock;

	private bool _isDisposed;

	private Thread? _workerThread;

	public JniExecutor(IDiagnosticLogger? logger)
	{
	}

	private void DoWork()
	{
	}

	public TResult? Run<TResult>(Func<TResult?> jniOperation, TimeSpan? timeout = null)
	{
		return default;
	}

	public void Run(Action jniOperation, TimeSpan? timeout = null)
	{
	}

	public void Dispose()
	{
	}
}
