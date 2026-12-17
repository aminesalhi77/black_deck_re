namespace Core5;

[Nullable(0)]
[NullableContext(1)]
internal static class JsonSerializer
{
	private static readonly JsonSerializerSettings Settings; //Field offset: 0x0
	private static readonly JsonSerializerSettings SettingsFormated; //Field offset: 0x8

	private static JsonSerializer() { }

	public static Entity EntityFromJson(string json) { }

	public static List ListFromJson(string json) { }

	public static string ToJson(Value value, bool formatted = false) { }

	public static string ToJson(List list, bool formatted = false) { }

	public static string ToJson(Entity entity, bool formatted = false) { }

	public static Value ValueFromJson(string json) { }

}

