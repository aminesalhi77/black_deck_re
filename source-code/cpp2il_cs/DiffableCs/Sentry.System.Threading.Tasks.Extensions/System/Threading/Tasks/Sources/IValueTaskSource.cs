namespace System.Threading.Tasks.Sources;

internal interface IValueTaskSource
{

	public void GetResult(short token) { }

	public ValueTaskSourceStatus GetStatus(short token) { }

	public void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

}

