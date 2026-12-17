namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ListExtensions
{
	private static readonly Random Rnd; //Field offset: 0x0

	private static ListExtensions() { }

	[Extension]
	public static int IndexOf(IReadOnlyList<T> self, T elementToFind) { }

	[Extension]
	public static int IndexOf(IEnumerable<T> obj, T value) { }

	[Extension]
	public static int IndexOf(IEnumerable<T> obj, T value, IEqualityComparer<T> comparer) { }

	[Extension]
	public static int IndexOf(IEnumerable<T> obj, Func<T, Boolean> match) { }

	[Extension]
	public static int IndexOf(Dictionary<TKey, TValue> dictionary, TKey key) { }

	[Extension]
	public static void ShuffleList(List<T> array) { }

	[Extension]
	public static IReadOnlyList<T> ShuffleList(IReadOnlyList<T> array) { }

}

