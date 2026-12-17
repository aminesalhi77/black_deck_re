using System;
using System.Collections;
using System.Collections.Generic;

namespace Grpc.Net.Client.Internal.Configuration;

internal sealed class Values<T, TInner> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IConfigValue where T : notnull where TInner : notnull
{
	internal readonly IList<TInner> Inner;

	private readonly IList<T> _values;

	internal readonly Func<T, TInner> _convertTo;

	internal readonly Func<TInner, T> _convertFrom;

	public T this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool IsReadOnly => false;

	object IConfigValue.Inner => null;

	public Values(IList<TInner> inner, Func<T, TInner> convertTo, Func<TInner, T> convertFrom)
	{
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
