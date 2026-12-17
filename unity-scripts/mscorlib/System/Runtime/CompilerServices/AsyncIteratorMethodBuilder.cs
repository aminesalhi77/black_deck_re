using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices;

[StructLayout((LayoutKind)3)]
public struct AsyncIteratorMethodBuilder
{
	private AsyncTaskMethodBuilder _methodBuilder;

	public static AsyncIteratorMethodBuilder Create()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void MoveNext<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
	{
	}

	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
	{
	}

	public void Complete()
	{
	}
}
