namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverterFactory : JsonConverterFactory
{
	public override bool CanConvert(Type type)
	{
		return false;
	}

	public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options)
	{
		return null;
	}
}
