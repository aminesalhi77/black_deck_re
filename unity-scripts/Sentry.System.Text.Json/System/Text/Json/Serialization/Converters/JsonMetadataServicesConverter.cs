namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonMetadataServicesConverter<T> : JsonResumableConverter<T>
{
	private readonly Func<JsonConverter<T>> _converterCreator;

	private readonly ConverterStrategy _converterStrategy;

	private JsonConverter<T> _converter;

	internal JsonConverter<T> Converter => null;

	internal override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal override Type KeyType => null;

	internal override Type ElementType => null;

	internal override bool ConstructorIsParameterized => false;

	public JsonMetadataServicesConverter(Func<JsonConverter<T>> converterCreator, ConverterStrategy converterStrategy)
	{
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
