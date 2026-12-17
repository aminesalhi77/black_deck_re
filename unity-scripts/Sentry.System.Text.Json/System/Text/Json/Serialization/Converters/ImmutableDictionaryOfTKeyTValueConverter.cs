using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal class ImmutableDictionaryOfTKeyTValueConverter<TDictionary, TKey, TValue> : DictionaryDefaultConverter<TDictionary, TKey, TValue> where TDictionary : IReadOnlyDictionary<TKey, TValue>
{
	internal sealed override bool CanHaveIdMetadata => false;
}
