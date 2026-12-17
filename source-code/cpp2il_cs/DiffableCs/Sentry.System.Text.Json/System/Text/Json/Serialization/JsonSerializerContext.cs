namespace System.Text.Json.Serialization;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonSerializerContext
{
	private Nullable<Boolean> _canUseSerializationLogic; //Field offset: 0x10
	internal JsonSerializerOptions _options; //Field offset: 0x18

	internal bool CanUseSerializationLogic
	{
		internal get { } //Length: 964
	}

	[Nullable(2)]
	protected abstract JsonSerializerOptions GeneratedSerializerOptions
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public JsonSerializerOptions Options
	{
		 get { } //Length: 140
	}

	[NullableContext(2)]
	protected JsonSerializerContext(JsonSerializerOptions options) { }

	internal bool get_CanUseSerializationLogic() { }

	[NullableContext(2)]
	protected abstract JsonSerializerOptions get_GeneratedSerializerOptions() { }

	public JsonSerializerOptions get_Options() { }

	public abstract JsonTypeInfo GetTypeInfo(Type type) { }

}

