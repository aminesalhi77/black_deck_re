namespace System.Text.Json.Serialization.Converters;

internal sealed class NullableConverter<T> : JsonConverter<T?> where T : struct
{
	private readonly JsonConverter<T> _converter;

	public NullableConverter(JsonConverter<T> converter)
	{
	}

	public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
	{
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T? value, JsonNumberHandling handling)
	{
	}
}
