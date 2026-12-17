using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks.Sources;

namespace Cysharp.Threading.Tasks;

public class AutoResetUniTaskCompletionSource : IUniTaskSource, IValueTaskSource, ITaskPoolNode<AutoResetUniTaskCompletionSource>
{
	private static TaskPool<AutoResetUniTaskCompletionSource> pool;

	private AutoResetUniTaskCompletionSource nextNode;

	private UniTaskCompletionSourceCore<AsyncUnit> core;

	private short version;

	public ref AutoResetUniTaskCompletionSource NextNode
	{
		get
		{
			throw null;
		}
	}

	static AutoResetUniTaskCompletionSource()
	{
	}

	private AutoResetUniTaskCompletionSource()
	{
	}

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource Create()
	{
		return null;
	}

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource CreateFromCanceled(CancellationToken cancellationToken, out short token)
	{
		token = default;
		return null;
	}

	[DebuggerHidden]
	public bool TrySetCanceled(CancellationToken cancellationToken = default(CancellationToken))
	{
		return false;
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

	[DebuggerHidden]
	private bool TryReturn()
	{
		return false;
	}
}
public class AutoResetUniTaskCompletionSource<T> : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, ITaskPoolNode<AutoResetUniTaskCompletionSource<T>>, IResolvePromise<T> where T : notnull
{
	private static TaskPool<AutoResetUniTaskCompletionSource<T>> pool;

	private AutoResetUniTaskCompletionSource<T> nextNode;

	private UniTaskCompletionSourceCore<T> core;

	private short version;

	public ref AutoResetUniTaskCompletionSource<T> NextNode
	{
		get
		{
			throw null;
		}
	}

	static AutoResetUniTaskCompletionSource()
	{
	}

	private AutoResetUniTaskCompletionSource()
	{
	}

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource<T> Create()
	{
		return null;
	}

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource<T> CreateFromCanceled(CancellationToken cancellationToken, out short token)
	{
		token = default;
		return null;
	}

	[DebuggerHidden]
	public bool TrySetResult(T result)
	{
		return false;
	}

	[DebuggerHidden]
	public bool TrySetCanceled(CancellationToken cancellationToken = default(CancellationToken))
	{
		return false;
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

	[DebuggerHidden]
	private bool TryReturn()
	{
		return false;
	}
}
