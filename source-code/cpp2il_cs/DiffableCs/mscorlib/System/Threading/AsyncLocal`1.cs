namespace System.Threading;

public sealed class AsyncLocal : IAsyncLocal
{
	private readonly Action<AsyncLocalValueChangedArgs`1<T>> m_valueChangedHandler; //Field offset: 0x0

	public T Value
	{
		 get { } //Length: 172
		 set { } //Length: 116
	}

	public AsyncLocal`1() { }

	public T get_Value() { }

	public void set_Value(T value) { }

	private override void System.Threading.IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged) { }

}

