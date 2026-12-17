namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class TransformConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones; //Field offset: 0x20
	internal BoneData target; //Field offset: 0x28
	internal float mixRotate; //Field offset: 0x30
	internal float mixX; //Field offset: 0x34
	internal float mixY; //Field offset: 0x38
	internal float mixScaleX; //Field offset: 0x3C
	internal float mixScaleY; //Field offset: 0x40
	internal float mixShearY; //Field offset: 0x44
	internal float offsetRotation; //Field offset: 0x48
	internal float offsetX; //Field offset: 0x4C
	internal float offsetY; //Field offset: 0x50
	internal float offsetScaleX; //Field offset: 0x54
	internal float offsetScaleY; //Field offset: 0x58
	internal float offsetShearY; //Field offset: 0x5C
	internal bool relative; //Field offset: 0x60
	internal bool local; //Field offset: 0x61

	public TransformConstraintData(string name) { }

}

