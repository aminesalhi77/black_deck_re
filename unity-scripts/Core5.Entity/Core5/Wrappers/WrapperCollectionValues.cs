using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

public class WrapperCollectionValues : ICollection<object>, IEnumerable<object>, IEnumerable
{
	private readonly ICollection<Value> _collection;

	public int Count => 0;

	public bool IsReadOnly => false;

	public WrapperCollectionValues(ICollection<Value> collection)
	{
	}

	public IEnumerator<object> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(object item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(object item)
	{
		return false;
	}

	public void CopyTo(object[] array, int arrayIndex)
	{
	}

	public bool Remove(object item)
	{
		return false;
	}
}
