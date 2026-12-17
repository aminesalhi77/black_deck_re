using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Google.Play.Common;

public abstract class PlayAsyncOperation<TResult, TError> : CustomYieldInstruction where TResult : notnull where TError : notnull
{
	[CompilerGenerated]
	private Action<PlayAsyncOperation<TResult, TError>> m_Completed;

	public bool IsDone { get; protected set; }

	public abstract bool IsSuccessful { get; }

	public TError Error { get; protected set; }

	public override bool keepWaiting => false;

	public virtual event Action<PlayAsyncOperation<TResult, TError>> Completed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public TResult GetResult()
	{
		return default;
	}

	protected void InvokeCompletedEvent()
	{
	}

	protected abstract TResult GetResultImpl();
}
