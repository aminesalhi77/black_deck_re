namespace BlackDeck.Data;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class DataWrapper
{

	[Extension]
	public static IList<T> To(IList<TSource> source) { }

	[Extension]
	[NullableContext(2)]
	public static IDictionary<TTargetKey, TTargetValue> To(IDictionary<TSourceKey, TSourceValue> source) { }

	[Extension]
	public static IReadOnlyList<T> ToRead(IReadOnlyList<TSource> source) { }

	[Extension]
	[NullableContext(2)]
	public static IReadOnlyDictionary<TTargetKey, TTargetValue> ToRead(IReadOnlyDictionary<TSourceKey, TSourceValue> source) { }

}

