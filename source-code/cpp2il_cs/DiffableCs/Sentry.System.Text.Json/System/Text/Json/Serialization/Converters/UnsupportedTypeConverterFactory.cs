namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverterFactory : JsonConverterFactory
{

	public UnsupportedTypeConverterFactory() { }

	public virtual bool CanConvert(Type type) { }

	public virtual JsonConverter CreateConverter(Type type, JsonSerializerOptions options) { }

}

