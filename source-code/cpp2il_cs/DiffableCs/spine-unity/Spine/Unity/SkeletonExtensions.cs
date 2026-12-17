namespace Spine.Unity;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SkeletonExtensions
{

	[Extension]
	public static Vector2[] GetLocalVertices(VertexAttachment va, Slot slot, Vector2[] buffer) { }

	[Extension]
	public static Quaternion GetQuaternion(Bone bone) { }

	[Extension]
	public static void GetWorldToLocalMatrix(Bone bone, out float ia, out float ib, out float ic, out float id) { }

	[Extension]
	public static void SetColor(Skeleton skeleton, Color color) { }

}

