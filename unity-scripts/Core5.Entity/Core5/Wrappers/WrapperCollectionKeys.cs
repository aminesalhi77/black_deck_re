using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

public sealed class WrapperCollectionKeys : ICollection<string>, IEnumerable<string>, IEnumerable
{
	private readonly ICollection<uint> _collection;

	public int Count => 0;

	public bool IsReadOnly => false;

	public WrapperCollectionKeys(ICollection<uint> collection)
	{
	}

	public IEnumerator<string> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(string keyName)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(string item)
	{
		return false;
	}

	public void CopyTo(string[] array, int arrayIndex)
	{
	}

	public bool Remove(string item)
	{
		return false;
	}
}
