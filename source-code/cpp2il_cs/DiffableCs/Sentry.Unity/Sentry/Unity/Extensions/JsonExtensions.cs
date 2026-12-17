namespace Sentry.Unity.Extensions;

[Extension]
internal static class JsonExtensions
{

	[Extension]
	public static Nullable<TEnum> GetEnumOrNull(JsonElement json, string name) { }

	[Extension]
	[NullableContext(1)]
	public static Nullable<JsonElement> GetPropertyOrNull(JsonElement json, string name) { }

}

