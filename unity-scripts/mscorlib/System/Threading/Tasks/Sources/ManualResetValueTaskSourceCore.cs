using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks.Sources;

[StructLayout((LayoutKind)3)]
public struct ManualResetValueTaskSourceCore<TResult>
{
	private Action<object> _continuation;

	private object _continuationState;

	private ExecutionContext _executionContext;

	private object _capturedContext;

	private bool _completed;

	private TResult _result;

	private ExceptionDispatchInfo _error;

	private short _version;

	public bool RunContinuationsAsynchronously { get; }

	public short Version => 0;

	public void Reset()
	{
	}

	public void SetResult(TResult result)
	{
	}

	public void SetException(Exception error)
	{
	}

	public ValueTaskSourceStatus GetStatus(short token)
	{
		return ValueTaskSourceStatus.Pending;
	}

	[StackTraceHidden]
	public TResult GetResult(short token)
	{
		return default;
	}

	public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
	{
	}

	private void ValidateToken(short token)
	{
	}

	private void SignalCompletion()
	{
	}

	private void InvokeContinuation()
	{
	}
}
