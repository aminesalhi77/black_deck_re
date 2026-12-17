using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Collections.Immutable;

internal static class ImmutableSortedDictionary
{
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, IComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source) where TKey : notnull where TValue : notnull
	{
		return null;
	}
}
[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
[DebuggerDisplay("Count = {Count}")]
internal sealed class ImmutableSortedDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection where TKey : notnull where TValue : notnull
{
	[DebuggerTypeProxy(typeof(ImmutableSortedDictionaryBuilderDebuggerProxy<, >))]
	[DefaultMember("Item")]
	[DebuggerDisplay("Count = {Count}")]
	public sealed class Builder : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private ImmutableSortedDictionary<TKey, TValue>.Node _root;

		private IComparer<TKey> _keyComparer;

		private IEqualityComparer<TValue> _valueComparer;

		private int _count;

		private ImmutableSortedDictionary<TKey, TValue> _immutable;

		private int _version;

		internal int Version => 0;

		private Node Root => null;

		public ImmutableSortedDictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public ImmutableSortedDictionary<TKey, TValue> ToImmutable()
		{
			return null;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_enumeratingStacks;

		private readonly Builder _builder = null;

		private readonly int _poolUserId = 0;

		private Node _root = null;

		private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack = null;

		private Node _current = null;

		private int _enumeratingBuilderVersion = 0;

		public KeyValuePair<TKey, TValue> Current => default;

		int ISecurePooledObjectUser.PoolUserId => 0;

		object IEnumerator.Current => null;

		internal Enumerator(Node root, Builder? builder = null)
		{
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		internal void ThrowIfDisposed()
		{
		}

		private void ThrowIfChanged()
		{
		}

		private void PushLeft(Node node)
		{
		}
	}

	[DebuggerDisplay("{_key} = {_value}")]
	internal sealed class Node : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		internal static readonly Node EmptyNode;

		private readonly TKey _key;

		private readonly TValue _value;

		private bool _frozen;

		private byte _height;

		private ImmutableSortedDictionary<TKey, TValue>.Node _left;

		private ImmutableSortedDictionary<TKey, TValue>.Node _right;

		public bool IsEmpty => false;

		public int Height => 0;

		public Node? Left => null;

		public Node? Right => null;

		public KeyValuePair<TKey, TValue> Value => default;

		internal IEnumerable<TKey> Keys => null;

		internal IEnumerable<TValue> Values => null;

		private Node()
		{
		}

		private Node(TKey key, TValue value, ImmutableSortedDictionary<TKey, TValue>.Node left, ImmutableSortedDictionary<TKey, TValue>.Node right, bool frozen = false)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		internal Enumerator GetEnumerator(Builder builder)
		{
			return default;
		}

		internal void CopyTo(Array array, int arrayIndex, int dictionarySize)
		{
		}

		internal static ImmutableSortedDictionary<TKey, TValue>.Node NodeTreeFromSortedDictionary(SortedDictionary<TKey, TValue> dictionary)
		{
			return null;
		}

		internal ImmutableSortedDictionary<TKey, TValue>.Node Add(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool mutated)
		{
			mutated = default;
			return null;
		}

		internal ImmutableSortedDictionary<TKey, TValue>.Node SetItem(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated)
		{
			replacedExistingValue = default;
			mutated = default;
			return null;
		}

		internal bool TryGetValue(TKey key, IComparer<TKey> keyComparer, [MaybeNullWhen(false)] out TValue value)
		{
			value = default;
			return false;
		}

		internal bool ContainsKey(TKey key, IComparer<TKey> keyComparer)
		{
			return false;
		}

		internal bool ContainsValue(TValue value, IEqualityComparer<TValue> valueComparer)
		{
			return false;
		}

		internal bool Contains(KeyValuePair<TKey, TValue> pair, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return false;
		}

		internal void Freeze()
		{
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node RotateLeft(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node RotateRight(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node DoubleLeft(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node DoubleRight(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return null;
		}

		private static int Balance(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return 0;
		}

		private static bool IsRightHeavy(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return false;
		}

		private static bool IsLeftHeavy(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return false;
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node MakeBalanced(ImmutableSortedDictionary<TKey, TValue>.Node tree)
		{
			return null;
		}

		private static ImmutableSortedDictionary<TKey, TValue>.Node NodeTreeFromList(IOrderedCollection<KeyValuePair<TKey, TValue>> items, int start, int length)
		{
			return null;
		}

		private ImmutableSortedDictionary<TKey, TValue>.Node SetOrAdd(TKey key, TValue value, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated)
		{
			replacedExistingValue = default;
			mutated = default;
			return null;
		}

		private ImmutableSortedDictionary<TKey, TValue>.Node Mutate(ImmutableSortedDictionary<TKey, TValue>.Node left = null, ImmutableSortedDictionary<TKey, TValue>.Node right = null)
		{
			return null;
		}

		private ImmutableSortedDictionary<TKey, TValue>.Node Search(TKey key, IComparer<TKey> keyComparer)
		{
			return null;
		}
	}

	public static readonly ImmutableSortedDictionary<TKey, TValue> Empty;

	private readonly ImmutableSortedDictionary<TKey, TValue>.Node _root;

	private readonly int _count;

	private readonly IComparer<TKey> _keyComparer;

	private readonly IEqualityComparer<TValue> _valueComparer;

	public IEqualityComparer<TValue> ValueComparer => null;

	public bool IsEmpty => false;

	public int Count => 0;

	public IEnumerable<TKey> Keys => null;

	public IEnumerable<TValue> Values => null;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	public IComparer<TKey> KeyComparer => null;

	public TValue this[TKey key] => default;

	TValue IDictionary<TKey, TValue>.this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => false;

	ICollection IDictionary.Keys => null;

	ICollection IDictionary.Values => null;

	object? IDictionary.this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	internal ImmutableSortedDictionary(IComparer<TKey>? keyComparer = null, IEqualityComparer<TValue>? valueComparer = null)
	{
	}

	private ImmutableSortedDictionary(ImmutableSortedDictionary<TKey, TValue>.Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
	{
	}

	public ImmutableSortedDictionary<TKey, TValue> Clear()
	{
		return null;
	}

	public ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items)
	{
		return null;
	}

	public ImmutableSortedDictionary<TKey, TValue> WithComparers(IComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)
	{
		return null;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool Contains(KeyValuePair<TKey, TValue> pair)
	{
		return false;
	}

	public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
	{
	}

	bool IDictionary<TKey, TValue>.Remove(TKey key)
	{
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Clear()
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	void IDictionary.Remove(object key)
	{
	}

	void IDictionary.Clear()
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	private static ImmutableSortedDictionary<TKey, TValue> Wrap(ImmutableSortedDictionary<TKey, TValue>.Node root, int count, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
	{
		return null;
	}

	private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair<TKey, TValue>> sequence, [NotNullWhen(true)] out ImmutableSortedDictionary<TKey, TValue> other)
	{
		other = null;
		return false;
	}

	private ImmutableSortedDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision, bool avoidToSortedMap)
	{
		return null;
	}

	private ImmutableSortedDictionary<TKey, TValue> Wrap(ImmutableSortedDictionary<TKey, TValue>.Node root, int adjustedCountIfDifferentRoot)
	{
		return null;
	}

	private ImmutableSortedDictionary<TKey, TValue> FillFromEmpty(IEnumerable<KeyValuePair<TKey, TValue>> items, bool overwriteOnCollision)
	{
		return null;
	}
}
