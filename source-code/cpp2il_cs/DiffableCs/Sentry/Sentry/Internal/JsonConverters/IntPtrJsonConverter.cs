namespace Sentry.Internal.JsonConverters;

[Nullable(0)]
[NullableContext(1)]
internal class IntPtrJsonConverter : JsonConverter<IntPtr>
{

	public IntPtrJsonConverter() { }

	public virtual void Write(Utf8JsonWriter writer, IntPtr value, JsonSerializerOptions options) { }

}

