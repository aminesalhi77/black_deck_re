namespace System.Text.Json.Serialization.Converters;

internal sealed class KeyValuePairConverter : SmallObjectWithParameterizedConstructorConverter<KeyValuePair`2<TKey, TValue>, TKey, TValue, Object, Object>
{
	private static readonly ConstructorInfo s_constructorInfo; //Field offset: 0x0
	private string _valueName; //Field offset: 0x0
	private string _keyName; //Field offset: 0x0

	private static KeyValuePairConverter`2() { }

	public KeyValuePairConverter`2() { }

	internal virtual void Initialize(JsonSerializerOptions options, JsonTypeInfo jsonTypeInfo = null) { }

}

