namespace Core5;

[Nullable(0)]
[NullableContext(1)]
public static class EntityKeys
{
	private static readonly ConcurrentDictionary<UInt32, String> Names; //Field offset: 0x0
	private static readonly ConcurrentDictionary<String, UInt32> Keys; //Field offset: 0x8

	private static EntityKeys() { }

	public static uint ComputeFNV1a(string text) { }

	public static uint GetKey(string keyName) { }

	public static string GetKeyName(uint key) { }

	public static void Register(string keyName, uint key) { }

}

