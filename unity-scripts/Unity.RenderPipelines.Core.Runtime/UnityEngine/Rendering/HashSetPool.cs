using System.Collections.Generic;

namespace UnityEngine.Rendering;

public static class HashSetPool<T> where T : notnull
{
	private static readonly ObjectPool<HashSet<T>> s_Pool;

	public static HashSet<T> Get()
	{
		return null;
	}

	public static ObjectPool<HashSet<T>>.PooledObject Get(out HashSet<T> value)
	{
		value = null;
		return default;
	}

	public static void Release(HashSet<T> toRelease)
	{
	}
}
