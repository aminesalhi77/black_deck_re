namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class PathAttachment : VertexAttachment
{
	internal Single[] lengths; //Field offset: 0x40
	internal bool closed; //Field offset: 0x48
	internal bool constantSpeed; //Field offset: 0x49

	public bool Closed
	{
		 get { } //Length: 8
	}

	public bool ConstantSpeed
	{
		 get { } //Length: 8
	}

	public Single[] Lengths
	{
		 get { } //Length: 8
	}

	public PathAttachment(string name) { }

	public bool get_Closed() { }

	public bool get_ConstantSpeed() { }

	public Single[] get_Lengths() { }

}

