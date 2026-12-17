using System.Runtime.CompilerServices;
using System.Threading;

namespace System.IO.Pipelines;

internal readonly struct CompletionData
{
	[CompilerGenerated]
	private readonly Action<object?>? Completion__BackingField;

	public Action<object?> Completion
	{
		[CompilerGenerated]
		get
		{
			return Completion__BackingField;
		}
	}

	public object? CompletionState { get; }

	public ExecutionContext? ExecutionContext { get; }

	public SynchronizationContext? SynchronizationContext { get; }

	public CompletionData(Action<object?> completion, object? completionState, ExecutionContext? executionContext, SynchronizationContext? synchronizationContext)
	{
		Completion = null;
		CompletionState = null;
		ExecutionContext = null;
		SynchronizationContext = null;
	}
}
