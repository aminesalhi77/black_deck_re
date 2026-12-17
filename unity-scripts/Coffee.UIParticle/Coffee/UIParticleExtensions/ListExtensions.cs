using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal static class ListExtensions
{
	public static bool SequenceEqualFast(this List<bool> self, List<bool> value)
	{
		return false;
	}

	public static int CountFast(this List<bool> self)
	{
		return 0;
	}

	public static bool AnyFast<T>(this List<T> self) where T : notnull, UnityEngine.Object
	{
		return false;
	}

	public static bool AnyFast<T>(this List<T> self, Predicate<T> predicate) where T : notnull, UnityEngine.Object
	{
		return false;
	}
}
