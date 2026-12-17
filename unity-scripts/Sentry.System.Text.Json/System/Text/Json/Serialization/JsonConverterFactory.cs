using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization;

internal abstract class JsonConverterFactory : JsonConverter
{
	internal sealed override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal sealed override Type? KeyType => null;

	internal sealed override Type? ElementType => null;

	internal sealed override Type TypeToConvert => null;

	public abstract JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options);

	internal override JsonPropertyInfo CreateJsonPropertyInfo()
	{
		return null;
	}

	internal override JsonParameterInfo CreateJsonParameterInfo()
	{
		return null;
	}

	internal JsonConverter GetConverterInternal(Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}

	internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal sealed override bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
