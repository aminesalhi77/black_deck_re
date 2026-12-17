namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableList
{

	[Extension]
	public static int IndexOf(IImmutableList<T> list, T item, IEqualityComparer<T> equalityComparer) { }

}

