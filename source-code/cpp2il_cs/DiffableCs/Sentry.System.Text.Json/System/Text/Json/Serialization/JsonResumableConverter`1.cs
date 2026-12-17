namespace System.Text.Json.Serialization;

internal abstract class JsonResumableConverter : JsonConverter<T>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 8
	}

	protected JsonResumableConverter`1() { }

	public virtual bool get_HandleNull() { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}

