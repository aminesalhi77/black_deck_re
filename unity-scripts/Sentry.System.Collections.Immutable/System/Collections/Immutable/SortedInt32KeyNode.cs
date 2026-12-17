using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Immutable;

[DebuggerDisplay("{_key} = {_value}")]
internal sealed class SortedInt32KeyNode<TValue> where TValue : notnull
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator : IEnumerator<KeyValuePair<int, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>, Enumerator> s_enumeratingStacks;

		private readonly int _poolUserId = 0;

		private SortedInt32KeyNode<TValue> _root = null;

		private SecurePooledObject<Stack<RefAsValueType<SortedInt32KeyNode<TValue>>>> _stack = null;

		private SortedInt32KeyNode<TValue> _current = null;

		public KeyValuePair<int, TValue> Current => default;

		int ISecurePooledObjectUser.PoolUserId => 0;

		object IEnumerator.Current => null;

		internal Enumerator(SortedInt32KeyNode<TValue> root)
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

		private void PushLeft(SortedInt32KeyNode<TValue> node)
		{
		}
	}

	internal static readonly SortedInt32KeyNode<TValue> EmptyNode;

	private readonly int _key;

	private readonly TValue _value;

	private bool _frozen;

	private byte _height;

	private SortedInt32KeyNode<TValue> _left;

	private SortedInt32KeyNode<TValue> _right;

	public bool IsEmpty => false;

	public int Height => 0;

	public SortedInt32KeyNode<TValue>? Left => null;

	public SortedInt32KeyNode<TValue>? Right => null;

	public KeyValuePair<int, TValue> Value => default;

	private SortedInt32KeyNode()
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	internal bool TryGetValue(int key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}
}
