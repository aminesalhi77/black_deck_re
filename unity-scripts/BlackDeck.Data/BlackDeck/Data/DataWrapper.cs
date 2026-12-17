using System.Collections.Generic;

namespace BlackDeck.Data;

public static class DataWrapper
{
	public static IList<T> To<TSource, T>(this IList<TSource> source) where TSource : notnull where T : notnull
	{
		return null;
	}

	public static IReadOnlyList<T> ToRead<TSource, T>(this IReadOnlyList<TSource> source) where TSource : notnull where T : notnull
	{
		return null;
	}

	public static IDictionary<TTargetKey?, TTargetValue?>? To<TSourceKey, TSourceValue, TTargetKey, TTargetValue>(this IDictionary<TSourceKey, TSourceValue> source)
	{
		return null;
	}

	public static IReadOnlyDictionary<TTargetKey?, TTargetValue?>? ToRead<TSourceKey, TSourceValue, TTargetKey, TTargetValue>(this IReadOnlyDictionary<TSourceKey, TSourceValue> source)
	{
		return null;
	}
}
