namespace System.Diagnostics;

internal sealed class SynchronizedList
{
	private readonly List<T> _list; //Field offset: 0x0
	private uint _version; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 28
	}

	public SynchronizedList`1() { }

	public void Add(T item) { }

	public bool AddIfNotExist(T item) { }

	public void EnumWithAction(Action<T, Object> action, object arg) { }

	public void EnumWithFunc(Function<T, TParent> func, ref ActivityCreationOptions<TParent>& data, ref ActivitySamplingResult samplingResult, ref ActivityCreationOptions<ActivityContext>& dataWithContext) { }

	public int get_Count() { }

	public bool Remove(T item) { }

}

