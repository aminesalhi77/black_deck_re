using System.Collections.Generic;

namespace System.Collections.Immutable;

internal static class ImmutableExtensions
{
	private class ListOfTWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
	{
		private readonly IList<T> _collection;

		public int Count => 0;

		public T this[int index] => default;

		internal ListOfTWrapper(IList<T> collection)
		{
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private class FallbackWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
	{
		private readonly IEnumerable<T> _sequence;

		private IList<T> _collection;

		public int Count => 0;

		public T this[int index] => default;

		internal FallbackWrapper(IEnumerable<T> sequence)
		{
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	internal static IOrderedCollection<T> AsOrderedCollection<T>(this IEnumerable<T> sequence) where T : notnull
	{
		return null;
	}

	internal static void ClearFastWhenEmpty<T>(this Stack<T> stack) where T : notnull
	{
	}

	internal static bool TryGetCount<T>(this IEnumerable<T> sequence, out int count) where T : notnull
	{
		count = default;
		return false;
	}

	internal static bool TryGetCount<T>(this IEnumerable sequence, out int count) where T : notnull
	{
		count = default;
		return false;
	}
}
