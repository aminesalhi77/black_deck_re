using System.Collections.Generic;
using System.Runtime.ExceptionServices;

namespace System.IO.Pipelines;

internal sealed class PipeCompletionCallbacks
{
	private readonly List<PipeCompletionCallback> _callbacks;

	private readonly Exception _exception;

	public PipeCompletionCallbacks(List<PipeCompletionCallback> callbacks, ExceptionDispatchInfo? edi)
	{
	}

	public void Execute()
	{
	}

	private void Execute(PipeCompletionCallback callback, ref List<Exception> exceptions)
	{
	}
}
