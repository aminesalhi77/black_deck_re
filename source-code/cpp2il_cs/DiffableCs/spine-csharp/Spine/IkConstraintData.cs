namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class IkConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones; //Field offset: 0x20
	internal BoneData target; //Field offset: 0x28
	internal int bendDirection; //Field offset: 0x30
	internal bool compress; //Field offset: 0x34
	internal bool stretch; //Field offset: 0x35
	internal bool uniform; //Field offset: 0x36
	internal float mix; //Field offset: 0x38
	internal float softness; //Field offset: 0x3C

	public IkConstraintData(string name) { }

}

