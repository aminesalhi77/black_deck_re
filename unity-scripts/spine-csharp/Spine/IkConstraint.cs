namespace Spine;

public class IkConstraint : IUpdatable
{
	internal readonly IkConstraintData data;

	internal readonly ExposedList<Bone> bones;

	internal Bone target;

	internal int bendDirection;

	internal bool compress;

	internal bool stretch;

	internal float mix;

	internal float softness;

	internal bool active;

	public Bone Target => null;

	public IkConstraint(IkConstraintData data, Skeleton skeleton)
	{
	}

	public void Update()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public static void Apply(Bone bone, float targetX, float targetY, bool compress, bool stretch, bool uniform, float alpha)
	{
	}

	public static void Apply(Bone parent, Bone child, float targetX, float targetY, int bendDir, bool stretch, bool uniform, float softness, float alpha)
	{
	}
}
