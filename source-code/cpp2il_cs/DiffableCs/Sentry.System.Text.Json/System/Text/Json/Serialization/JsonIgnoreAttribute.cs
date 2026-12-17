namespace System.Text.Json.Serialization;

[AttributeUsage(384, AllowMultiple = False)]
internal sealed class JsonIgnoreAttribute : JsonAttribute
{
	[CompilerGenerated]
	private JsonIgnoreCondition <Condition>k__BackingField; //Field offset: 0x10

	public JsonIgnoreCondition Condition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CompilerGenerated]
	public JsonIgnoreCondition get_Condition() { }

}

