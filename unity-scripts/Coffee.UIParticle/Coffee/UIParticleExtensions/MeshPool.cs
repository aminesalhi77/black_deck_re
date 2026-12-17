using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal static class MeshPool
{
	private static readonly Stack<Mesh> s_Pool;

	private static readonly HashSet<int> s_HashPool;

	public static void Init()
	{
	}

	static MeshPool()
	{
	}

	public static Mesh Rent()
	{
		return null;
	}

	public static void Return(Mesh mesh)
	{
	}
}
