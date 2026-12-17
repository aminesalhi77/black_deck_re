using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks.Sources;

namespace System.IO.Pipelines;

[DebuggerDisplay("CanceledState = {_awaitableState}, IsCompleted = {IsCompleted}")]
internal struct PipeAwaitable
{
	[Flags]
	private enum AwaitableState
	{
		None = 0,
		Completed = 1,
		Running = 2,
		Canceled = 4,
		UseSynchronizationContext = 8
	}

	private sealed class SchedulingContext
	{
		public SynchronizationContext? SynchronizationContext { get; set; }

		public ExecutionContext? ExecutionContext { get; set; }
	}

	private AwaitableState _awaitableState = AwaitableState.None;

	private Action<object?>? _completion = null;

	private object? _completionState = null;

	private SchedulingContext? _schedulingContext = null;

	private CancellationTokenRegistration _cancellationTokenRegistration = default;

	private CancellationToken _cancellationToken = default;

	private CancellationToken CancellationToken => default;

	public bool IsCompleted => false;

	public PipeAwaitable(bool completed, bool useSynchronizationContext)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void BeginOperation(CancellationToken cancellationToken, Action<object?> callback, object? state)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Complete(out CompletionData completionData)
	{
		completionData = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ExtractCompletion(out CompletionData completionData)
	{
		completionData = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetUncompleted()
	{
	}

	public void OnCompleted(Action<object?> continuation, object? state, ValueTaskSourceOnCompletedFlags flags, out CompletionData completionData, out bool doubleCompletion)
	{
		completionData = default;
		doubleCompletion = default;
	}

	public void Cancel(out CompletionData completionData)
	{
		completionData = default;
	}

	public void CancellationTokenFired(out CompletionData completionData)
	{
		completionData = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool ObserveCancellation()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public CancellationTokenRegistration ReleaseCancellationTokenRegistration(out CancellationToken cancellationToken)
	{
		cancellationToken = default;
		return default;
	}
}
