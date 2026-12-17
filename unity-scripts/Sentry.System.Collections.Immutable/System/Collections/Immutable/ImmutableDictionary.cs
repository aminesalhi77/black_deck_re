using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy<, >))]
[DebuggerDisplay("Count = {Count}")]
internal sealed class ImmutableDictionary<TKey, TValue> : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IImmutableDictionaryInternal<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection where TKey : notnull where TValue : notnull
{
	[DebuggerDisplay("Count = {Count}")]
	[DefaultMember("Item")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryBuilderDebuggerProxy<, >))]
	public sealed class Builder
	{
		private int _version;

		internal int Version => 0;
	}

	internal sealed class Comparers : IEqualityComparer<HashBucket>, IEqualityComparer<KeyValuePair<TKey, TValue>>
	{
		internal static readonly Comparers Default;

		private readonly IEqualityComparer<TKey> _keyComparer;

		private readonly IEqualityComparer<TValue> _valueComparer;

		internal IEqualityComparer<TKey> KeyComparer => null;

		internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer => null;

		internal IEqualityComparer<TValue> ValueComparer => null;

		internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
		}

		public bool Equals(HashBucket x, HashBucket y)
		{
			return false;
		}

		public int GetHashCode(HashBucket obj)
		{
			return 0;
		}

		bool IEqualityComparer<KeyValuePair<TKey, TValue>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
		{
			return false;
		}

		int IEqualityComparer<KeyValuePair<TKey, TValue>>.GetHashCode(KeyValuePair<TKey, TValue> obj)
		{
			return 0;
		}

		internal static ImmutableDictionary<TKey, TValue>.Comparers Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer)
		{
			return null;
		}
	}

	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly Builder _builder = null;

		private SortedInt32KeyNode<HashBucket>.Enumerator _mapEnumerator = default;

		private HashBucket.Enumerator _bucketEnumerator = default;

		private int _enumeratingBuilderVersion = 0;

		public KeyValuePair<TKey, TValue> Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(SortedInt32KeyNode<HashBucket> root, Builder? builder = null)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}

		private void ThrowIfChanged()
		{
		}
	}

	internal readonly struct HashBucket : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		internal struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private enum Position
			{
				BeforeFirst = 0,
				First = 1,
				Additional = 2,
				End = 3
			}

			private readonly HashBucket _bucket = default;

			private Position _currentPosition = default;

			private ImmutableList<KeyValuePair<TKey, TValue>>.Enumerator _additionalEnumerator = default;

			object IEnumerator.Current => null;

			public KeyValuePair<TKey, TValue> Current => default;

			internal Enumerator(HashBucket bucket)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			public void Dispose()
			{
			}
		}

		private readonly KeyValuePair<TKey, TValue> _firstValue;

		private readonly ImmutableList<KeyValuePair<TKey, TValue>>.Node _additionalElements;

		internal bool IsEmpty => false;

		internal KeyValuePair<TKey, TValue> FirstValue => default;

		internal ImmutableList<KeyValuePair<TKey, TValue>>.Node AdditionalElements => null;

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

		public override bool Equals(object? obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		internal bool TryGetValue(TKey key, Comparers comparers, [MaybeNullWhen(false)] out TValue value)
		{
			value = default;
			return false;
		}

		internal void Freeze()
		{
		}
	}

	private readonly struct MutationInput
	{
		private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root = null;

		private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers = null;

		internal SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> Root => null;

		internal ImmutableDictionary<TKey, TValue>.Comparers Comparers => null;

		internal IEqualityComparer<TKey> KeyComparer => null;

		internal IEqualityComparer<TValue> ValueComparer => null;

		internal MutationInput(ImmutableDictionary<TKey, TValue> map)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_Keys_003Ed__25 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TKey _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ImmutableDictionary<TKey, TValue> _003C_003E4__this;

		private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator _003C_003E7__wrap1;

		private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator _003C_003E7__wrap2;

		TKey IEnumerator<TKey>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003Cget_Keys_003Ed__25(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_Values_003Ed__27 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TValue _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ImmutableDictionary<TKey, TValue> _003C_003E4__this;

		private SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket>.Enumerator _003C_003E7__wrap1;

		private ImmutableDictionary<TKey, TValue>.HashBucket.Enumerator _003C_003E7__wrap2;

		TValue IEnumerator<TValue>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003Cget_Values_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static readonly ImmutableDictionary<TKey, TValue> Empty;

	private static readonly Action<KeyValuePair<int, ImmutableDictionary<TKey, TValue>.HashBucket>> s_FreezeBucketAction;

	private readonly int _count;

	private readonly SortedInt32KeyNode<ImmutableDictionary<TKey, TValue>.HashBucket> _root;

	private readonly ImmutableDictionary<TKey, TValue>.Comparers _comparers;

	public int Count => 0;

	public bool IsEmpty => false;

	public IEqualityComparer<TValue> ValueComparer => null;

	public IEnumerable<TKey> Keys
	{
		[IteratorStateMachine(typeof(ImmutableDictionary<, >._003Cget_Keys_003Ed__25))]
		get
		{
			return null;
		}
	}

	public IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(ImmutableDictionary<, >._003Cget_Values_003Ed__27))]
		get
		{
			return null;
		}
	}

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	private MutationInput Origin => default;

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

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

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

	private ImmutableDictionary(ImmutableDictionary<TKey, TValue>.Comparers comparers = null)
	{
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

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public Enumerator GetEnumerator()
	{
		return default;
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

	void ICollection.CopyTo(Array array, int arrayIndex)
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

	private static bool ContainsKey(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return false;
	}

	private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, ImmutableDictionary<TKey, TValue>.MutationInput origin)
	{
		return false;
	}

	private static bool TryGetValue(TKey key, ImmutableDictionary<TKey, TValue>.MutationInput origin, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}
}
