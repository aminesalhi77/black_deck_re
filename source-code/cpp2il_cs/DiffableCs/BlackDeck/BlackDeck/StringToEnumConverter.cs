namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class StringToEnumConverter
{
	private static readonly Dictionary<Type, Dictionary`2<String, Object>> Cache; //Field offset: 0x0

	private static StringToEnumConverter() { }

	private static Dictionary<String, Object> CreateCache(Type enumType) { }

	public static T StringToEnum(string value) { }

	public static object StringToEnum(Type enumType, string value) { }

}

