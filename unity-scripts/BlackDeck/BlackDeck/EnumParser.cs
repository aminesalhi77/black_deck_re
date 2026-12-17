using System;
using System.Collections.Generic;

namespace BlackDeck;

public static class EnumParser<T> where T : notnull, Enum
{
	private static T[] ValueArray;

	private static Dictionary<string, T> ValuesDict;

	public static T[] GetValues()
	{
		return null;
	}

	public static T GetValue(string name)
	{
		return default;
	}

	public static bool TryGetValue(string name, out T value)
	{
		value = default;
		return false;
	}

	private static void InitializeMap()
	{
	}
}
