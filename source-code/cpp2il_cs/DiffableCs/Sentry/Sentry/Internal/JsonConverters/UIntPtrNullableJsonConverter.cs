namespace Sentry.Internal.JsonConverters;

[Nullable(0)]
[NullableContext(1)]
internal class UIntPtrNullableJsonConverter : JsonConverter<Nullable`1<UIntPtr>>
{

	public UIntPtrNullableJsonConverter() { }

	public virtual void Write(Utf8JsonWriter writer, Nullable<UIntPtr> value, JsonSerializerOptions options) { }

}

