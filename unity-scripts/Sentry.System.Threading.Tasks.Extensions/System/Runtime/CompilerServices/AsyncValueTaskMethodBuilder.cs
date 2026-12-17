using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices;

[StructLayout((LayoutKind)3)]
internal struct AsyncValueTaskMethodBuilder
{
	private AsyncTaskMethodBuilder _methodBuilder;

	private bool _haveResult;

	private bool _useBuilder;

	public ValueTask Task => default;

	public static AsyncValueTaskMethodBuilder Create()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
	{
	}

	public void SetStateMachine(IAsyncStateMachine stateMachine)
	{
	}

	public void SetResult()
	{
	}

	public void SetException(Exception exception)
	{
	}

	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
	{
	}
}
[StructLayout((LayoutKind)3)]
internal struct AsyncValueTaskMethodBuilder<TResult>
{
	private AsyncTaskMethodBuilder<TResult> _methodBuilder;

	private TResult _result;

	private bool _haveResult;

	private bool _useBuilder;
}
