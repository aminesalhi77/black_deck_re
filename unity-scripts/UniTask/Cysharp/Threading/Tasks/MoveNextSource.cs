using System;
using System.Threading.Tasks.Sources;

namespace Cysharp.Threading.Tasks;

public abstract class MoveNextSource : IUniTaskSource<bool>, IUniTaskSource, IValueTaskSource, IValueTaskSource<bool>
{
	protected UniTaskCompletionSourceCore<bool> completionSource;

	public bool GetResult(short token)
	{
		return false;
	}

	public UniTaskStatus GetStatus(short token)
	{
		return UniTaskStatus.Pending;
	}

	public void OnCompleted(Action<object> continuation, object state, short token)
	{
	}

	public UniTaskStatus UnsafeGetStatus()
	{
		return UniTaskStatus.Pending;
	}

	void IUniTaskSource.GetResult(short token)
	{
	}
}
