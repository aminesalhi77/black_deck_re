namespace Cysharp.Threading.Tasks;

[NullableContext(1)]
public interface IUniTaskSource : IValueTaskSource
{

	public void GetResult(short token) { }

	public UniTaskStatus GetStatus(short token) { }

	public void OnCompleted(Action<Object> continuation, object state, short token) { }

	private void System.Threading.Tasks.Sources.IValueTaskSource.GetResult(short token) { }

	private ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource.GetStatus(short token) { }

	private void System.Threading.Tasks.Sources.IValueTaskSource.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

	public UniTaskStatus UnsafeGetStatus() { }

}

