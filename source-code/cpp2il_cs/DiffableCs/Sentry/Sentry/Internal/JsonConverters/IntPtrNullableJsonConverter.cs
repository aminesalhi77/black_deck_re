namespace Sentry.Internal.JsonConverters;

[Nullable(0)]
[NullableContext(1)]
internal class IntPtrNullableJsonConverter : JsonConverter<Nullable`1<IntPtr>>
{

	public IntPtrNullableJsonConverter() { }

	public virtual void Write(Utf8JsonWriter writer, Nullable<IntPtr> value, JsonSerializerOptions options) { }

}

