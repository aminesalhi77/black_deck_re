using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions;

internal class CombineInstanceEx
{
	private int count;

	public long hash;

	public int index;

	private readonly List<CombineInstance> combineInstances;

	public Mesh mesh;

	public Matrix4x4 transform;

	public void Combine()
	{
	}

	public void Clear()
	{
	}

	public void Push(Mesh mesh, Matrix4x4 transform)
	{
	}
}
