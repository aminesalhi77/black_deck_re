namespace System.Text.Json;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonNamingPolicy
{
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <CamelCase>k__BackingField; //Field offset: 0x0

	private static JsonNamingPolicy() { }

	protected JsonNamingPolicy() { }

	public abstract string ConvertName(string name) { }

}

