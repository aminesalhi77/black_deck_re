namespace System.Text.Json.Serialization.Converters;

internal sealed class NullableConverter : JsonConverter<Nullable`1<T>>
{
	private readonly JsonConverter<T> _converter; //Field offset: 0x0

	public NullableConverter`1(JsonConverter<T> converter) { }

	public virtual void Write(Utf8JsonWriter writer, Nullable<T> value, JsonSerializerOptions options) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, Nullable<T> value, JsonNumberHandling handling) { }

}

