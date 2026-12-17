namespace Spine;

public class MeshAttachment : VertexAttachment, IHasTextureRegion
{
	internal TextureRegion region;

	internal string path;

	internal float[] regionUVs;

	internal float[] uvs;

	internal int[] triangles;

	internal float r;

	internal float g;

	internal float b;

	internal float a;

	internal int hullLength;

	private MeshAttachment parentMesh;

	private Sequence sequence;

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

	public int HullLength
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float[] UVs => null;

	public int[] Triangles => null;

	public float R => 0f;

	public float G => 0f;

	public float B => 0f;

	public float A => 0f;

	public string Path
	{
		set
		{
		}
	}

	public Sequence Sequence
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MeshAttachment ParentMesh
	{
		set
		{
		}
	}

	public int[] Edges { get; set; }

	public float Width { get; set; }

	public float Height { get; set; }

	public MeshAttachment(string name)
		: base(null)
	{
	}

	public void UpdateRegion()
	{
	}

	public override void ComputeWorldVertices(Slot slot, int start, int count, float[] worldVertices, int offset, int stride = 2)
	{
	}
}
