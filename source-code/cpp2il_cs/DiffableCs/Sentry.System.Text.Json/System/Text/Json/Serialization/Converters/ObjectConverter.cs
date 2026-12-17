namespace System.Text.Json.Serialization.Converters;

internal sealed class ObjectConverter : JsonConverter<Object>
{

	public ObjectConverter() { }

	public virtual void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

