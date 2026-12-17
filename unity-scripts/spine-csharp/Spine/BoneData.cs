namespace Spine;

public class BoneData
{
	internal int index;

	internal string name;

	internal BoneData parent;

	internal float length;

	internal float x;

	internal float y;

	internal float rotation;

	internal float scaleX;

	internal float scaleY;

	internal float shearX;

	internal float shearY;

	internal TransformMode transformMode;

	internal bool skinRequired;

	public int Index => 0;

	public string Name => null;

	public float Length
	{
		set
		{
		}
	}

	public float X => 0f;

	public float Y => 0f;

	public float Rotation => 0f;

	public TransformMode TransformMode => TransformMode.Normal;

	public BoneData(int index, string name, BoneData parent)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
