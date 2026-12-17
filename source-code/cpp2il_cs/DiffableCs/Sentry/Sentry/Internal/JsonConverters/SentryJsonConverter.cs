namespace Sentry.Internal.JsonConverters;

[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
[NullableContext(1)]
internal class SentryJsonConverter : JsonConverter<Object>
{

	public SentryJsonConverter() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	public virtual void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

}

