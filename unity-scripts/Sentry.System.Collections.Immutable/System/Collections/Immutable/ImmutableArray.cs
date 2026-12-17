using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace System.Collections.Immutable;

internal static class ImmutableArray
{
	internal static readonly byte[] TwoElementArray;

	public static ImmutableArray<T>.Builder CreateBuilder<T>(int initialCapacity) where T : notnull
	{
		return null;
	}
}
[System.Runtime.Versioning.NonVersionable]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal struct ImmutableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<ImmutableArray<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T> where T : notnull
{
	[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy<>))]
	[DebuggerDisplay("Count = {Count}")]
	public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__50 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			public ImmutableArray<T>.Builder _003C_003E4__this;

			private int _003Ci_003E5__2;

			T IEnumerator<T>.Current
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
			public _003CGetEnumerator_003Ed__50(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private T[] _elements;

		private int _count;

		public int Capacity => 0;

		public int Count
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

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

		bool ICollection<T>.IsReadOnly => false;

		internal Builder(int capacity)
		{
		}

		private static void ThrowIndexOutOfRangeException()
		{
		}

		public ImmutableArray<T> MoveToImmutable()
		{
			return default;
		}

		public void Clear()
		{
		}

		public void Insert(int index, T item)
		{
		}

		public void Add(T item)
		{
		}

		public bool Remove(T element)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void CopyTo(T[] array, int index)
		{
		}

		private void EnsureCapacity(int capacity)
		{
		}

		public int IndexOf(T item)
		{
			return 0;
		}

		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(ImmutableArray<>.Builder._003CGetEnumerator_003Ed__50))]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public struct Enumerator
	{
		private readonly T[] _array = null;

		private int _index = 0;

		public T Current => default;

		internal Enumerator(T[] array)
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private static readonly IEnumerator<T> s_EmptyEnumerator;

		private readonly T[] _array;

		private int _index;

		public T Current => default;

		object IEnumerator.Current => null;

		private EnumeratorObject(T[] array)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public void Dispose()
		{
		}

		internal static IEnumerator<T> Create(T[] array)
		{
			return null;
		}
	}

	public static readonly ImmutableArray<T> Empty;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	internal T[]? array = null;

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

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection<T>.IsReadOnly => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int ICollection<T>.Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int IReadOnlyCollection<T>.Count => 0;

	T IReadOnlyList<T>.this[int index] => default;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool IList.IsFixedSize => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool IList.IsReadOnly => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	int ICollection.Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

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

	public T this[int index]
	{
		[System.Runtime.Versioning.NonVersionable]
		get
		{
			return default;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public int Length
	{
		[System.Runtime.Versioning.NonVersionable]
		get
		{
			return 0;
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public bool IsDefault => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	Array? IImmutableArray.Array => null;

	public ReadOnlySpan<T> AsSpan()
	{
		return default;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T>? equalityComparer)
	{
		return 0;
	}

	public bool Contains(T item)
	{
		return false;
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

	int IList.Add(object value)
	{
		return 0;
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

	void IList.RemoveAt(int index)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
	{
		return false;
	}

	int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
	{
		return 0;
	}

	int IStructuralComparable.CompareTo(object other, IComparer comparer)
	{
		return 0;
	}

	internal ImmutableArray(T[]? items)
	{
	}

	public void CopyTo(T[] destination, int destinationIndex)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	[System.Runtime.Versioning.NonVersionable]
	public bool Equals(ImmutableArray<T> other)
	{
		return false;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	internal void ThrowNullRefIfNotInitialized()
	{
	}

	private void ThrowInvalidOperationIfNotInitialized()
	{
	}
}
