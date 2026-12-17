using System;
using System.Collections.Generic;

namespace BlackDeck;

public static class StringToEnumConverter
{
	private static readonly Dictionary<Type, Dictionary<string, object>> Cache;

	public static T StringToEnum<T>(string value) where T : notnull
	{
		return default;
	}

	public static object StringToEnum(Type enumType, string value)
	{
		return null;
	}

	private static Dictionary<string, object> CreateCache(Type enumType)
	{
		return null;
	}
}
