namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonMetadataServicesConverter : JsonResumableConverter<T>
{
	private readonly Func<JsonConverter`1<T>> _converterCreator; //Field offset: 0x0
	private readonly ConverterStrategy _converterStrategy; //Field offset: 0x0
	private JsonConverter<T> _converter; //Field offset: 0x0

	internal virtual bool ConstructorIsParameterized
	{
		internal get { } //Length: 48
	}

	internal JsonConverter<T> Converter
	{
		internal get { } //Length: 76
	}

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 44
	}

	internal virtual Type KeyType
	{
		internal get { } //Length: 44
	}

	public JsonMetadataServicesConverter`1(Func<JsonConverter`1<T>> converterCreator, ConverterStrategy converterStrategy) { }

	internal virtual bool get_ConstructorIsParameterized() { }

	internal JsonConverter<T> get_Converter() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	internal virtual Type get_KeyType() { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

}

