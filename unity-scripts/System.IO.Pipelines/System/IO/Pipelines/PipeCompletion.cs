using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.IO.Pipelines;

[DebuggerDisplay("IsCompleted = {IsCompleted}")]
internal struct PipeCompletion
{
	private static readonly object? s_completedSuccessfully;

	private object? _state;

	private List<PipeCompletionCallback>? _callbacks;

	public bool IsCompleted => false;

	public bool IsFaulted => false;

	public PipeCompletionCallbacks? TryComplete(Exception? exception = null)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsCompletedOrThrow()
	{
		return false;
	}

	private PipeCompletionCallbacks? GetCallbacks()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
