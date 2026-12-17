namespace System.Collections.Specialized;

[Serializable]
public class ListDictionary : IDictionary, ICollection, IEnumerable
{
	private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private ListDictionary _list;

		private DictionaryNode _current;

		private int _version;

		private bool _start;

		public object Current => null;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public NodeEnumerator(ListDictionary list)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private class NodeKeyValueCollection : ICollection, IEnumerable
	{
		private class NodeKeyValueEnumerator : IEnumerator
		{
			private ListDictionary _list;

			private DictionaryNode _current;

			private int _version;

			private bool _isKeys;

			private bool _start;

			public object Current => null;

			public NodeKeyValueEnumerator(ListDictionary list, bool isKeys)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		private ListDictionary _list;

		private bool _isKeys;

		int ICollection.Count => 0;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public NodeKeyValueCollection(ListDictionary list, bool isKeys)
		{
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	public class DictionaryNode
	{
		public object key;

		public object value;

		public DictionaryNode next;
	}

	private DictionaryNode head;

	private int version;

	private int count;

	private readonly IComparer comparer;

	[NonSerialized]
	private object _syncRoot;

	public object this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Count => 0;

	public ICollection Keys => null;

	public bool IsReadOnly => false;

	public bool IsFixedSize => false;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	public ICollection Values => null;

	public ListDictionary()
	{
	}

	public ListDictionary(IComparer comparer)
	{
	}

	public void Add(object key, object value)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Remove(object key)
	{
	}
}
