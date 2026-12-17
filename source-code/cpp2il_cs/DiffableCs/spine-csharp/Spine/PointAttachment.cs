namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class PointAttachment : Attachment
{
	internal float x; //Field offset: 0x18
	internal float y; //Field offset: 0x1C
	internal float rotation; //Field offset: 0x20

	public PointAttachment(string name) { }

	public void ComputeWorldPosition(Bone bone, out float ox, out float oy) { }

	public float ComputeWorldRotation(Bone bone) { }

}

