namespace Spine;

public static class SpineSkeletonExtensions
{
	public static bool IsWeighted(this VertexAttachment va)
	{
		return false;
	}

	public static bool InheritsRotation(this TransformMode mode)
	{
		return false;
	}

	public static bool InheritsScale(this TransformMode mode)
	{
		return false;
	}
}
