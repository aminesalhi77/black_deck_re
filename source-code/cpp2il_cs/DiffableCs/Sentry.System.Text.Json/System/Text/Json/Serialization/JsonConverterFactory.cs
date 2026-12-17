namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonConverterFactory : JsonConverter
{

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal virtual Type ElementType
	{
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal virtual Type KeyType
	{
		internal get { } //Length: 8
	}

	internal virtual Type TypeToConvert
	{
		internal get { } //Length: 8
	}

	protected JsonConverterFactory() { }

	public abstract JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual JsonParameterInfo CreateJsonParameterInfo() { }

	internal virtual JsonPropertyInfo CreateJsonPropertyInfo() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	internal virtual Type get_KeyType() { }

	internal virtual Type get_TypeToConvert() { }

	internal JsonConverter GetConverterInternal(Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

}

