namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
internal abstract class JsonTypeInfo : JsonTypeInfo
{
	private Action<Utf8JsonWriter, T> _serialize; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Action<Utf8JsonWriter, T> SerializeHandler
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	internal JsonTypeInfo`1(Type type, JsonSerializerOptions options) { }

	public Action<Utf8JsonWriter, T> get_SerializeHandler() { }

	 void set_SerializeHandler(Action<Utf8JsonWriter, T> value) { }

}

