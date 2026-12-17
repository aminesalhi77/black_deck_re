using Newtonsoft.Json;

namespace Core5;

internal static class JsonSerializer
{
	private static readonly JsonSerializerSettings Settings;

	private static readonly JsonSerializerSettings SettingsFormated;

	static JsonSerializer()
	{
	}

	public static Entity EntityFromJson(string json)
	{
		return null;
	}

	public static Value ValueFromJson(string json)
	{
		return null;
	}

	public static List ListFromJson(string json)
	{
		return null;
	}

	public static string ToJson(Value value, bool formatted = false)
	{
		return null;
	}

	public static string ToJson(List list, bool formatted = false)
	{
		return null;
	}

	public static string ToJson(Entity entity, bool formatted = false)
	{
		return null;
	}
}
