namespace Spine;

public class IkConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones;

	internal BoneData target;

	internal int bendDirection;

	internal bool compress;

	internal bool stretch;

	internal bool uniform;

	internal float mix;

	internal float softness;

	public IkConstraintData(string name)
		: base(null)
	{
	}
}
