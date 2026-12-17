namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class BoneData
{
	internal int index; //Field offset: 0x10
	internal string name; //Field offset: 0x18
	internal BoneData parent; //Field offset: 0x20
	internal float length; //Field offset: 0x28
	internal float x; //Field offset: 0x2C
	internal float y; //Field offset: 0x30
	internal float rotation; //Field offset: 0x34
	internal float scaleX; //Field offset: 0x38
	internal float scaleY; //Field offset: 0x3C
	internal float shearX; //Field offset: 0x40
	internal float shearY; //Field offset: 0x44
	internal TransformMode transformMode; //Field offset: 0x48
	internal bool skinRequired; //Field offset: 0x4C

	public int Index
	{
		 get { } //Length: 8
	}

	public float Length
	{
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public float Rotation
	{
		 get { } //Length: 8
	}

	public TransformMode TransformMode
	{
		 get { } //Length: 8
	}

	public float X
	{
		 get { } //Length: 8
	}

	public float Y
	{
		 get { } //Length: 8
	}

	public BoneData(int index, string name, BoneData parent) { }

	public int get_Index() { }

	public string get_Name() { }

	public float get_Rotation() { }

	public TransformMode get_TransformMode() { }

	public float get_X() { }

	public float get_Y() { }

	public void set_Length(float value) { }

	public virtual string ToString() { }

}

