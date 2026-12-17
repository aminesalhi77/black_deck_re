namespace System.Text.Json.Serialization.Converters;

internal sealed class IReadOnlyDictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TDictionary, TKey, TValue>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 100
	}

	public IReadOnlyDictionaryOfTKeyTValueConverter`3() { }

	internal virtual Type get_RuntimeType() { }

}

