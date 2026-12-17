namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal sealed class JsonSerializableAttribute : JsonAttribute
{
	public JsonSerializableAttribute(Type type)
	{
	}
}
