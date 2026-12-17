namespace Spine;

public class Sequence
{
	private static int nextID;

	private static readonly object nextIdLock;

	internal readonly int id;

	internal readonly TextureRegion[] regions;

	internal int start;

	internal int digits;

	internal int setupIndex;

	public int Start
	{
		set
		{
		}
	}

	public int Digits
	{
		set
		{
		}
	}

	public int SetupIndex
	{
		set
		{
		}
	}

	public TextureRegion[] Regions => null;

	public int Id => 0;

	public Sequence(int count)
	{
	}

	public void Apply(Slot slot, IHasTextureRegion attachment)
	{
	}

	public string GetPath(string basePath, int index)
	{
		return null;
	}
}
