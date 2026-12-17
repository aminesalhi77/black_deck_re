using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Sources;

namespace Cysharp.Threading.Tasks.CompilerServices;

internal sealed class AsyncUniTask<TStateMachine> : IStateMachineRunnerPromise, IUniTaskSource, IValueTaskSource, ITaskPoolNode<AsyncUniTask<TStateMachine>> where TStateMachine : notnull, IAsyncStateMachine
{
	private static TaskPool<AsyncUniTask<TStateMachine>> pool;

	private readonly Action returnDelegate;

	private TStateMachine stateMachine;

	private UniTaskCompletionSourceCore<AsyncUnit> core;

	private AsyncUniTask<TStateMachine> nextNode;

	public Action MoveNext { get; }

	public ref AsyncUniTask<TStateMachine> NextNode
	{
		get
		{
			throw null;
		}
	}

	public UniTask Task
	{
		[DebuggerHidden]
		get
		{
			return default;
		}
	}

	private AsyncUniTask()
	{
	}

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunnerPromise runnerPromiseFieldRef)
	{
	}

	static AsyncUniTask()
	{
	}

	private void Return()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	private void Run()
	{
	}

	[DebuggerHidden]
	public void SetResult()
	{
	}

	[DebuggerHidden]
	public void SetException(Exception exception)
	{
	}

	[DebuggerHidden]
	public void GetResult(short token)
	{
	}

	[DebuggerHidden]
	public UniTaskStatus GetStatus(short token)
	{
		return UniTaskStatus.Pending;
	}

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus()
	{
		return UniTaskStatus.Pending;
	}

	[DebuggerHidden]
	public void OnCompleted(Action<object> continuation, object state, short token)
	{
	}
}
internal sealed class AsyncUniTask<TStateMachine, T> : IStateMachineRunnerPromise<T>, IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, ITaskPoolNode<AsyncUniTask<TStateMachine, T>> where TStateMachine : notnull, IAsyncStateMachine where T : notnull
{
	private static TaskPool<AsyncUniTask<TStateMachine, T>> pool;

	private readonly Action returnDelegate;

	private TStateMachine stateMachine;

	private UniTaskCompletionSourceCore<T> core;

	private AsyncUniTask<TStateMachine, T> nextNode;

	public Action MoveNext { get; }

	public ref AsyncUniTask<TStateMachine, T> NextNode
	{
		get
		{
			throw null;
		}
	}

	public UniTask<T> Task
	{
		[DebuggerHidden]
		get
		{
			return default;
		}
	}

	private AsyncUniTask()
	{
	}

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunnerPromise<T> runnerPromiseFieldRef)
	{
	}

	static AsyncUniTask()
	{
	}

	private void Return()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	private void Run()
	{
	}

	[DebuggerHidden]
	public void SetResult(T result)
	{
	}

	[DebuggerHidden]
	public void SetException(Exception exception)
	{
	}

	[DebuggerHidden]
	public T GetResult(short token)
	{
		return default;
	}

	[DebuggerHidden]
	void IUniTaskSource.GetResult(short token)
	{
	}

	[DebuggerHidden]
	public UniTaskStatus GetStatus(short token)
	{
		return UniTaskStatus.Pending;
	}

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus()
	{
		return UniTaskStatus.Pending;
	}

	[DebuggerHidden]
	public void OnCompleted(Action<object> continuation, object state, short token)
	{
	}
}
