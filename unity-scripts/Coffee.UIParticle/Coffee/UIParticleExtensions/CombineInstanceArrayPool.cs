using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal static class CombineInstanceArrayPool
{
	private static readonly Dictionary<int, CombineInstance[]> s_Pool;

	public static void Init()
	{
	}

	static CombineInstanceArrayPool()
	{
	}

	public static CombineInstance[] Get(List<CombineInstance> src)
	{
		return null;
	}

	public static CombineInstance[] Get(List<CombineInstanceEx> src, int count)
	{
		return null;
	}
}
