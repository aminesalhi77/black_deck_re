using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpMapConverter<TMap, TKey, TValue> : DictionaryDefaultConverter<TMap, TKey, TValue> where TMap : IEnumerable<KeyValuePair<TKey, TValue>>
{
	private readonly Func<IEnumerable<Tuple<TKey, TValue>>, TMap> _mapConstructor;

	internal override bool CanHaveIdMetadata => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpMapConverter()
	{
	}
}
