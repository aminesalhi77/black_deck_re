namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class SlotData
{
	internal int index; //Field offset: 0x10
	internal string name; //Field offset: 0x18
	internal BoneData boneData; //Field offset: 0x20
	internal float r; //Field offset: 0x28
	internal float g; //Field offset: 0x2C
	internal float b; //Field offset: 0x30
	internal float a; //Field offset: 0x34
	internal float r2; //Field offset: 0x38
	internal float g2; //Field offset: 0x3C
	internal float b2; //Field offset: 0x40
	internal bool hasSecondColor; //Field offset: 0x44
	internal string attachmentName; //Field offset: 0x48
	internal BlendMode blendMode; //Field offset: 0x50

	public BlendMode BlendMode
	{
		 get { } //Length: 8
	}

	public int Index
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public SlotData(int index, string name, BoneData boneData) { }

	public BlendMode get_BlendMode() { }

	public int get_Index() { }

	public string get_Name() { }

	public virtual string ToString() { }

}

