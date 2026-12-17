namespace System.IO.Pipelines;

[DebuggerDisplay("IsCompleted = {IsCompleted}")]
[Nullable(0)]
[NullableContext(2)]
internal struct PipeCompletion
{
	private static readonly object s_completedSuccessfully; //Field offset: 0x0
	private object _state; //Field offset: 0x0
	private List<PipeCompletionCallback> _callbacks; //Field offset: 0x8

	public bool IsCompleted
	{
		 get { } //Length: 16
	}

	public bool IsFaulted
	{
		 get { } //Length: 96
	}

	private static PipeCompletion() { }

	public bool get_IsCompleted() { }

	public bool get_IsFaulted() { }

	private PipeCompletionCallbacks GetCallbacks() { }

	public bool IsCompletedOrThrow() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	public PipeCompletionCallbacks TryComplete(Exception exception = null) { }

}

