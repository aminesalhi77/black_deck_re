namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
internal class ExceptionHolder
{
	private ExceptionDispatchInfo exception; //Field offset: 0x10
	private bool calledGet; //Field offset: 0x18

	public ExceptionHolder(ExceptionDispatchInfo exception) { }

	protected virtual void Finalize() { }

	public ExceptionDispatchInfo GetException() { }

}

