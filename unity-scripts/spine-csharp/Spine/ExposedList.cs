using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Spine;

[DebuggerDisplay("Count={Count}")]
public class ExposedList<T> : IEnumerable<T>, IEnumerable where T : notnull
{
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private ExposedList<T> l = null;

		private int next = 0;

		private int ver = 0;

		private T current = default;

		public T Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(ExposedList<T> l)
		{
		}

		public void Dispose()
		{
		}

		private void VerifyState()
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

	public T[] Items;

	public int Count;

	private const int DefaultCapacity = 4;

	private static readonly T[] EmptyArray;

	private int version;

	public int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ExposedList()
	{
	}

	public ExposedList(int capacity)
	{
	}

	public void Add(T item)
	{
	}

	public void GrowIfNeeded(int addedCount)
	{
	}

	public ExposedList<T> Resize(int newSize)
	{
		return null;
	}

	public void EnsureCapacity(int min)
	{
	}

	public void Clear(bool clearArray = true)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	private void Shift(int start, int delta)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public void TrimExcess()
	{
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
