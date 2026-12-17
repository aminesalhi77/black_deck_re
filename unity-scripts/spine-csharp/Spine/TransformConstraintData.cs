namespace Spine;

public class TransformConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones;

	internal BoneData target;

	internal float mixRotate;

	internal float mixX;

	internal float mixY;

	internal float mixScaleX;

	internal float mixScaleY;

	internal float mixShearY;

	internal float offsetRotation;

	internal float offsetX;

	internal float offsetY;

	internal float offsetScaleX;

	internal float offsetScaleY;

	internal float offsetShearY;

	internal bool relative;

	internal bool local;

	public TransformConstraintData(string name)
		: base(null)
	{
	}
}
