using System.Collections.Concurrent;

namespace Core5;

public static class EntityKeys
{
	private static readonly ConcurrentDictionary<uint, string> Names;

	private static readonly ConcurrentDictionary<string, uint> Keys;

	public static void Register(string keyName, uint key)
	{
	}

	public static uint GetKey(string keyName)
	{
		return 0u;
	}

	public static string GetKeyName(uint key)
	{
		return null;
	}

	public static uint ComputeFNV1a(string text)
	{
		return 0u;
	}
}
