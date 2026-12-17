using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal static class MeshHelper
{
	private static readonly List<CombineInstanceEx> s_CachedInstance;

	private static int count;

	public static List<bool> activeMeshIndices { get; private set; }

	public static void Init()
	{
	}

	static MeshHelper()
	{
	}

	private static CombineInstanceEx Get(int index, long hash)
	{
		return null;
	}

	public static Mesh GetTemporaryMesh()
	{
		return null;
	}

	public static void Push(int index, long hash, Mesh mesh, Matrix4x4 transform)
	{
	}

	public static void Clear()
	{
	}

	public static void CombineMesh(Mesh result)
	{
	}

	public static void DiscardTemporaryMesh(Mesh mesh)
	{
	}
}
