namespace Spine.Unity;

public class SkeletonRendererInstruction
{
	public readonly ExposedList<SubmeshInstruction> submeshInstructions;

	public bool immutableTriangles;

	public bool hasActiveClipping;

	public int rawVertexCount;

	public readonly ExposedList<Attachment> attachments;

	public void Clear()
	{
	}

	public void SetWithSubset(ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh)
	{
	}

	public void Set(SkeletonRendererInstruction other)
	{
	}

	public static bool GeometryNotEqual(SkeletonRendererInstruction a, SkeletonRendererInstruction b)
	{
		return false;
	}
}
