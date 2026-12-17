namespace Spine;

public class TransformConstraint : IUpdatable
{
	internal readonly TransformConstraintData data;

	internal readonly ExposedList<Bone> bones;

	internal Bone target;

	internal float mixRotate;

	internal float mixX;

	internal float mixY;

	internal float mixScaleX;

	internal float mixScaleY;

	internal float mixShearY;

	internal bool active;

	public ExposedList<Bone> Bones => null;

	public Bone Target => null;

	public TransformConstraint(TransformConstraintData data, Skeleton skeleton)
	{
	}

	public void Update()
	{
	}

	private void ApplyAbsoluteWorld()
	{
	}

	private void ApplyRelativeWorld()
	{
	}

	private void ApplyAbsoluteLocal()
	{
	}

	private void ApplyRelativeLocal()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
