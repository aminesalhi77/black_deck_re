namespace System.IO.Pipelines;

internal sealed class PipeCompletionCallbacks
{
	private readonly List<PipeCompletionCallback> _callbacks; //Field offset: 0x10
	private readonly Exception _exception; //Field offset: 0x18

	[NullableContext(1)]
	public PipeCompletionCallbacks(List<PipeCompletionCallback> callbacks, ExceptionDispatchInfo edi) { }

	public void Execute() { }

	private void Execute(PipeCompletionCallback callback, ref List<Exception>& exceptions) { }

}

