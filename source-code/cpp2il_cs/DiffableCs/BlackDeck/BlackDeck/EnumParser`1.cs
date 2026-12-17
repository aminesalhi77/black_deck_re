namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class EnumParser
{
	private static T[] ValueArray; //Field offset: 0x0
	private static Dictionary<String, T> ValuesDict; //Field offset: 0x0

	public static T GetValue(string name) { }

	public static T[] GetValues() { }

	private static void InitializeMap() { }

	public static bool TryGetValue(string name, out T value) { }

}

