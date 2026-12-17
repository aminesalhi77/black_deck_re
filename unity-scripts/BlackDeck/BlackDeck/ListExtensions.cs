using System;
using System.Collections.Generic;

namespace BlackDeck;

public static class ListExtensions
{
	private static readonly Random Rnd;

	public static void ShuffleList<T>(this List<T> array) where T : notnull
	{
	}

	public static IReadOnlyList<T> ShuffleList<T>(this IReadOnlyList<T> array) where T : notnull
	{
		return null;
	}

	public static int IndexOf<T>(this IReadOnlyList<T> self, T elementToFind) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IEnumerable<T> obj, T value) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IEnumerable<T> obj, T value, IEqualityComparer<T> comparer) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<T>(this IEnumerable<T> obj, Func<T, bool> match) where T : notnull
	{
		return 0;
	}

	public static int IndexOf<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key) where TKey : notnull where TValue : notnull
	{
		return 0;
	}
}
