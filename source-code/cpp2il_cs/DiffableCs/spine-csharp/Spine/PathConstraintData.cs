namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class PathConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones; //Field offset: 0x20
	internal SlotData target; //Field offset: 0x28
	internal PositionMode positionMode; //Field offset: 0x30
	internal SpacingMode spacingMode; //Field offset: 0x34
	internal RotateMode rotateMode; //Field offset: 0x38
	internal float offsetRotation; //Field offset: 0x3C
	internal float position; //Field offset: 0x40
	internal float spacing; //Field offset: 0x44
	internal float mixRotate; //Field offset: 0x48
	internal float mixX; //Field offset: 0x4C
	internal float mixY; //Field offset: 0x50

	public ExposedList<BoneData> Bones
	{
		 get { } //Length: 8
	}

	public PathConstraintData(string name) { }

	public ExposedList<BoneData> get_Bones() { }

}

