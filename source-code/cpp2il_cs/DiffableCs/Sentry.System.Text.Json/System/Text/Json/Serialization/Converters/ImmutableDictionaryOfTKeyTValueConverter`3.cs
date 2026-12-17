namespace System.Text.Json.Serialization.Converters;

internal class ImmutableDictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TDictionary, TKey, TValue>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	public ImmutableDictionaryOfTKeyTValueConverter`3() { }

	internal virtual bool get_CanHaveIdMetadata() { }

}

