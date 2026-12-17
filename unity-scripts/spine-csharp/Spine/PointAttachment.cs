namespace Spine;

public class PointAttachment : Attachment
{
	internal float x;

	internal float y;

	internal float rotation;

	public PointAttachment(string name)
		: base(null)
	{
	}

	public void ComputeWorldPosition(Bone bone, out float ox, out float oy)
	{
		ox = default;
		oy = default;
	}

	public float ComputeWorldRotation(Bone bone)
	{
		return 0f;
	}
}
