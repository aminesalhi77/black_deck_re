namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class TransformConstraint : IUpdatable
{
	internal readonly TransformConstraintData data; //Field offset: 0x10
	internal readonly ExposedList<Bone> bones; //Field offset: 0x18
	internal Bone target; //Field offset: 0x20
	internal float mixRotate; //Field offset: 0x28
	internal float mixX; //Field offset: 0x2C
	internal float mixY; //Field offset: 0x30
	internal float mixScaleX; //Field offset: 0x34
	internal float mixScaleY; //Field offset: 0x38
	internal float mixShearY; //Field offset: 0x3C
	internal bool active; //Field offset: 0x40

	public ExposedList<Bone> Bones
	{
		 get { } //Length: 8
	}

	public Bone Target
	{
		 get { } //Length: 8
	}

	public TransformConstraint(TransformConstraintData data, Skeleton skeleton) { }

	private void ApplyAbsoluteLocal() { }

	private void ApplyAbsoluteWorld() { }

	private void ApplyRelativeLocal() { }

	private void ApplyRelativeWorld() { }

	public ExposedList<Bone> get_Bones() { }

	public Bone get_Target() { }

	public virtual string ToString() { }

	public override void Update() { }

}

