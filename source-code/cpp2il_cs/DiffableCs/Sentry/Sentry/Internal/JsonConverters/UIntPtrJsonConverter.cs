namespace Sentry.Internal.JsonConverters;

[Nullable(0)]
[NullableContext(1)]
internal class UIntPtrJsonConverter : JsonConverter<UIntPtr>
{

	public UIntPtrJsonConverter() { }

	public virtual void Write(Utf8JsonWriter writer, UIntPtr value, JsonSerializerOptions options) { }

}

