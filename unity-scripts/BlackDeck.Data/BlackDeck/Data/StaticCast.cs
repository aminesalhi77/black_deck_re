using System;
using UnityEngine;

namespace BlackDeck.Data;

internal static class StaticCast
{
	private static bool _isInit;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void Init()
	{
	}
}
public static class StaticCast<T1, T2> where T1 : notnull where T2 : notnull
{
	internal static Func<T1, T2>? cast;

	public static Func<T1, T2> Cast => null;

	private static T2 UniversalCast(T1 value)
	{
		return default;
	}
}
