using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Collections.Immutable;

internal static class ImmutableList
{
	public static int IndexOf<T>(this IImmutableList<T> list, T item, IEqualityComparer<T>? equalityComparer) where T : notnull
	{
		return 0;
	}
}
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
[DebuggerDisplay("Count = {Count}")]
internal sealed class ImmutableList<T> : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T> where T : notnull
{
	[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy<>))]
	[DebuggerDisplay("Count = {Count}")]
	[DefaultMember("Item")]
	public sealed class Builder
	{
		private int _version;

		internal int Version => 0;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<Node>>, Enumerator> s_EnumeratingStacks;

		private readonly Builder _builder = null;

		private readonly int _poolUserId = 0;

		private readonly int _startIndex = 0;

		private readonly int _count = 0;

		private int _remainingCount = 0;

		private readonly bool _reversed = false;

		private Node _root = null;

		private SecurePooledObject<Stack<RefAsValueType<Node>>> _stack = null;

		private Node _current = null;

		private int _enumeratingBuilderVersion = 0;

		int ISecurePooledObjectUser.PoolUserId => 0;

		public T Current => default;

		object? IEnumerator.Current => null;

		internal Enumerator(Node root, Builder? builder = null, int startIndex = -1, int count = -1, bool reversed = false)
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

		private void ResetStack()
		{
		}

		private Node NextBranch(Node node)
		{
			return null;
		}

		private Node PreviousBranch(Node node)
		{
			return null;
		}

		private void ThrowIfDisposed()
		{
		}

		private void ThrowIfChanged()
		{
		}

		private void PushNext(Node node)
		{
		}
	}

	[DefaultMember("Item")]
	[DebuggerDisplay("{_key}")]
	internal sealed class Node : IEnumerable<T>, IEnumerable
	{
		internal static readonly Node EmptyNode;

		private T _key;

		private bool _frozen;

		private byte _height;

		private int _count;

		private ImmutableList<T>.Node _left;

		private ImmutableList<T>.Node _right;

		public bool IsEmpty => false;

		public int Height => 0;

		public Node? Left => null;

		public Node? Right => null;

		public T Value => default;

		public int Count => 0;

		private Node()
		{
		}

		internal ref T ItemRef(int index)
		{
			throw null;
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		[ExcludeFromCodeCoverage]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		internal int IndexOf(T item, IEqualityComparer<T>? equalityComparer)
		{
			return 0;
		}

		internal bool Contains(T item, IEqualityComparer<T> equalityComparer)
		{
			return false;
		}

		internal int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
		{
			return 0;
		}

		internal void CopyTo(T[] array, int arrayIndex)
		{
		}

		internal void CopyTo(Array array, int arrayIndex)
		{
		}

		internal void Freeze()
		{
		}

		private static bool Contains(ImmutableList<T>.Node node, T value, IEqualityComparer<T> equalityComparer)
		{
			return false;
		}
	}

	public static readonly ImmutableList<T> Empty;

	private readonly ImmutableList<T>.Node _root;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsEmpty => false;

	public int Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	public T this[int index] => default;

	T IOrderedCollection<T>.this[int index] => default;

	T IList<T>.this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	bool ICollection<T>.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	object? IList.this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal ImmutableList()
	{
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public int IndexOf(T item, int index, int count, IEqualityComparer<T>? equalityComparer)
	{
		return 0;
	}

	public bool Contains(T value)
	{
		return false;
	}

	public int IndexOf(T value)
	{
		return 0;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void IList<T>.Insert(int index, T item)
	{
	}

	void IList<T>.RemoveAt(int index)
	{
	}

	void ICollection<T>.Add(T item)
	{
	}

	void ICollection<T>.Clear()
	{
	}

	bool ICollection<T>.Remove(T item)
	{
		return false;
	}

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
	}

	int IList.Add(object value)
	{
		return 0;
	}

	void IList.RemoveAt(int index)
	{
	}

	void IList.Clear()
	{
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	private static bool IsCompatibleObject(object value)
	{
		return false;
	}
}
