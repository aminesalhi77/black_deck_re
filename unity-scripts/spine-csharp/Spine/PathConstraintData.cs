namespace Spine;

public class PathConstraintData : ConstraintData
{
	internal ExposedList<BoneData> bones;

	internal SlotData target;

	internal PositionMode positionMode;

	internal SpacingMode spacingMode;

	internal RotateMode rotateMode;

	internal float offsetRotation;

	internal float position;

	internal float spacing;

	internal float mixRotate;

	internal float mixX;

	internal float mixY;

	public ExposedList<BoneData> Bones => null;

	public PathConstraintData(string name)
		: base(null)
	{
	}
}
