namespace Spine;

public class SlotData
{
	internal int index;

	internal string name;

	internal BoneData boneData;

	internal float r;

	internal float g;

	internal float b;

	internal float a;

	internal float r2;

	internal float g2;

	internal float b2;

	internal bool hasSecondColor;

	internal string attachmentName;

	internal BlendMode blendMode;

	public int Index => 0;

	public string Name => null;

	public BlendMode BlendMode => BlendMode.Normal;

	public SlotData(int index, string name, BoneData boneData)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
