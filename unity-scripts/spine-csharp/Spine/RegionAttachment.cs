namespace Spine;

public class RegionAttachment : Attachment, IHasTextureRegion
{
	internal TextureRegion region;

	internal float x;

	internal float y;

	internal float rotation;

	internal float scaleX;

	internal float scaleY;

	internal float width;

	internal float height;

	internal float[] offset;

	internal float[] uvs;

	internal float r;

	internal float g;

	internal float b;

	internal float a;

	internal Sequence sequence;

	public float X => 0f;

	public float Y => 0f;

	public float Rotation => 0f;

	public float ScaleX => 0f;

	public float ScaleY => 0f;

	public float Width => 0f;

	public float Height => 0f;

	public float R => 0f;

	public float G => 0f;

	public float B => 0f;

	public float A => 0f;

	public string Path { set; }

	public TextureRegion Region
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float[] UVs => null;

	public Sequence Sequence => null;

	public RegionAttachment(string name)
		: base(null)
	{
	}

	public void UpdateRegion()
	{
	}

	public void ComputeWorldVertices(Slot slot, float[] worldVertices, int offset, int stride = 2)
	{
	}
}
