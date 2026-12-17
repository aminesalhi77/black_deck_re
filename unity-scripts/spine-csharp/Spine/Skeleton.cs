namespace Spine;

public class Skeleton
{
	internal SkeletonData data;

	internal ExposedList<Bone> bones;

	internal ExposedList<Slot> slots;

	internal ExposedList<Slot> drawOrder;

	internal ExposedList<IkConstraint> ikConstraints;

	internal ExposedList<TransformConstraint> transformConstraints;

	internal ExposedList<PathConstraint> pathConstraints;

	internal ExposedList<IUpdatable> updateCache;

	internal Skin skin;

	internal float r;

	internal float g;

	internal float b;

	internal float a;

	private float scaleX;

	private float scaleY;

	internal float x;

	internal float y;

	public SkeletonData Data => null;

	public ExposedList<Bone> Bones => null;

	public ExposedList<Slot> Slots => null;

	public ExposedList<Slot> DrawOrder => null;

	public ExposedList<IkConstraint> IkConstraints => null;

	public ExposedList<TransformConstraint> TransformConstraints => null;

	public Skin Skin => null;

	public float R
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float G
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float B
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float A
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float ScaleX
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float ScaleY
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Bone RootBone => null;

	public Skeleton(SkeletonData data)
	{
	}

	public void UpdateCache()
	{
	}

	private void SortIkConstraint(IkConstraint constraint)
	{
	}

	private void SortTransformConstraint(TransformConstraint constraint)
	{
	}

	private void SortPathConstraint(PathConstraint constraint)
	{
	}

	private void SortPathConstraintAttachment(Skin skin, int slotIndex, Bone slotBone)
	{
	}

	private void SortPathConstraintAttachment(Attachment attachment, Bone slotBone)
	{
	}

	private void SortBone(Bone bone)
	{
	}

	private static void SortReset(ExposedList<Bone> bones)
	{
	}

	public void UpdateWorldTransform()
	{
	}

	public void SetToSetupPose()
	{
	}

	public void SetBonesToSetupPose()
	{
	}

	public void SetSlotsToSetupPose()
	{
	}

	public Bone FindBone(string boneName)
	{
		return null;
	}

	public Slot FindSlot(string slotName)
	{
		return null;
	}

	public void SetSkin(string skinName)
	{
	}

	public void SetSkin(Skin newSkin)
	{
	}

	public Attachment GetAttachment(int slotIndex, string attachmentName)
	{
		return null;
	}
}
