namespace System.Threading;

public sealed class AsyncLocal<T> : IAsyncLocal
{
	private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler;

	public T Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	void IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged)
	{
	}
}
