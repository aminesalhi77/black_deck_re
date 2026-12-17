using System.Collections;
using System.Collections.Generic;

namespace System.Net;

public class HttpListenerPrefixCollection : ICollection<string>, IEnumerable<string>, IEnumerable
{
	private List<string> prefixes;

	private HttpListener listener;

	public int Count => 0;

	public bool IsReadOnly => false;

	public bool IsSynchronized => false;

	internal HttpListenerPrefixCollection(HttpListener listener)
	{
	}

	public void Add(string uriPrefix)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(string uriPrefix)
	{
		return false;
	}

	public void CopyTo(string[] array, int offset)
	{
	}

	public void CopyTo(Array array, int offset)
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

	public bool Remove(string uriPrefix)
	{
		return false;
	}

	internal HttpListenerPrefixCollection()
	{
	}
}
