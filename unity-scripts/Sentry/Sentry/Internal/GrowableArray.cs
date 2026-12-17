using System;
using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal struct GrowableArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : notnull
{
	public struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int cur = 0;

		private int end = 0;

		private T[] array = null;

		object IEnumerator.Current => null;

		public T Current => default;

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

		internal GrowableArrayEnumerator(GrowableArray<T> growableArray)
		{
		}
	}

	private T[] array;

	private int arrayLength;

	public T this[int index] => default;

	public int Count => 0;

	public override string ToString()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}
}
