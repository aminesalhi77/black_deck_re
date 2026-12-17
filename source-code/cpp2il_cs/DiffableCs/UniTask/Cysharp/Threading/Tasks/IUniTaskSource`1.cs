namespace Cysharp.Threading.Tasks;

[NullableContext(1)]
public interface IUniTaskSource : IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
{

	public T GetResult(short token) { }

	public UniTaskStatus GetStatus(short token) { }

	public void OnCompleted(Action<Object> continuation, object state, short token) { }

	private T System.Threading.Tasks.Sources.IValueTaskSource<T>.GetResult(short token) { }

	private ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource<T>.GetStatus(short token) { }

	private void System.Threading.Tasks.Sources.IValueTaskSource<T>.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

}

