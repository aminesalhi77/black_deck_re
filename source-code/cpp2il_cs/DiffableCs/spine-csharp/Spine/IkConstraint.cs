namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class IkConstraint : IUpdatable
{
	internal readonly IkConstraintData data; //Field offset: 0x10
	internal readonly ExposedList<Bone> bones; //Field offset: 0x18
	internal Bone target; //Field offset: 0x20
	internal int bendDirection; //Field offset: 0x28
	internal bool compress; //Field offset: 0x2C
	internal bool stretch; //Field offset: 0x2D
	internal float mix; //Field offset: 0x30
	internal float softness; //Field offset: 0x34
	internal bool active; //Field offset: 0x38

	public Bone Target
	{
		 get { } //Length: 8
	}

	public IkConstraint(IkConstraintData data, Skeleton skeleton) { }

	public static void Apply(Bone bone, float targetX, float targetY, bool compress, bool stretch, bool uniform, float alpha) { }

	public static void Apply(Bone parent, Bone child, float targetX, float targetY, int bendDir, bool stretch, bool uniform, float softness, float alpha) { }

	public Bone get_Target() { }

	public virtual string ToString() { }

	public override void Update() { }

}

