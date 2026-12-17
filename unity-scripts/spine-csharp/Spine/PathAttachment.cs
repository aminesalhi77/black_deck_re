namespace Spine;

public class PathAttachment : VertexAttachment
{
	internal float[] lengths;

	internal bool closed;

	internal bool constantSpeed;

	public float[] Lengths => null;

	public bool Closed => false;

	public bool ConstantSpeed => false;

	public PathAttachment(string name)
		: base(null)
	{
	}
}
