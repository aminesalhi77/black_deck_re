namespace UnityEngine.Experimental.Rendering;

internal readonly struct XRView
{
	internal readonly Matrix4x4 projMatrix = default;

	internal readonly Matrix4x4 viewMatrix = default;

	internal readonly Rect viewport = default;

	internal readonly Mesh occlusionMesh = null;

	internal readonly int textureArraySlice = 0;

	internal readonly Vector2 eyeCenterUV = default;

	internal XRView(Matrix4x4 projMatrix, Matrix4x4 viewMatrix, Rect viewport, Mesh occlusionMesh, int textureArraySlice)
	{
	}

	private static Vector2 ComputeEyeCenterUV(Matrix4x4 proj)
	{
		return default;
	}
}
