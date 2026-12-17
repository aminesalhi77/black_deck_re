using System.Collections;
using System.Collections.Generic;

namespace System.Diagnostics;

public class ActivityTagsCollection : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	public struct Enumerator : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
	{
		private List<KeyValuePair<string, object>>.Enumerator _enumerator = default;

		public KeyValuePair<string, object?> Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(List<KeyValuePair<string, object>> list)
		{
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}
	}

	private List<KeyValuePair<string, object>> _list;

	public object? this[string key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ICollection<string> Keys => null;

	public ICollection<object?> Values => null;

	public bool IsReadOnly => false;

	public int Count => 0;

	public void Add(string key, object? value)
	{
	}

	public void Add(KeyValuePair<string, object?> item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<string, object?> item)
	{
		return false;
	}

	public bool ContainsKey(string key)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
	{
	}

	IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public bool Remove(string key)
	{
		return false;
	}

	public bool Remove(KeyValuePair<string, object?> item)
	{
		return false;
	}

	public bool TryGetValue(string key, out object? value)
	{
		value = null;
		return false;
	}

	private int FindIndex(string key)
	{
		return 0;
	}
}
