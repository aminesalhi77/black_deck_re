using System.Collections.Generic;

namespace System.Diagnostics;

internal sealed class SynchronizedList<T>
{
	private readonly List<T> _list;

	private uint _version;

	public int Count => 0;

	public void Add(T item)
	{
	}

	public bool AddIfNotExist(T item)
	{
		return false;
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void EnumWithFunc<TParent>(ActivitySource.Function<T, TParent> func, ref ActivityCreationOptions<TParent> data, ref ActivitySamplingResult samplingResult, ref ActivityCreationOptions<ActivityContext> dataWithContext)
	{
	}

	public void EnumWithAction(Action<T, object> action, object arg)
	{
	}
}
