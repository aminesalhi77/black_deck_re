namespace Spine;

[Extension]
public static class SpineSkeletonExtensions
{

	[Extension]
	public static bool InheritsRotation(TransformMode mode) { }

	[Extension]
	public static bool InheritsScale(TransformMode mode) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsWeighted(VertexAttachment va) { }

}

