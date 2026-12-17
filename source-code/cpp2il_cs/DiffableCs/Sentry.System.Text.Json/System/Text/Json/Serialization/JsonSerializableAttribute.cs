namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonSerializableAttribute : JsonAttribute
{

	[NullableContext(1)]
	public JsonSerializableAttribute(Type type) { }

}

