using UnityEngine;

namespace Spine.Unity;

public static class SkeletonExtensions
{
	public static void SetColor(this Skeleton skeleton, Color color)
	{
	}

	public static Quaternion GetQuaternion(this Bone bone)
	{
		return default;
	}

	public static void GetWorldToLocalMatrix(this Bone bone, out float ia, out float ib, out float ic, out float id)
	{
		ia = default;
		ib = default;
		ic = default;
		id = default;
	}

	public static Vector2[] GetLocalVertices(this VertexAttachment va, Slot slot, Vector2[] buffer)
	{
		return null;
	}
}
