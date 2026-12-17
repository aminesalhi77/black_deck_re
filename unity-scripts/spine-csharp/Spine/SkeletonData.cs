namespace Spine;

public class SkeletonData
{
	internal string name;

	internal ExposedList<BoneData> bones;

	internal ExposedList<SlotData> slots;

	internal ExposedList<Skin> skins;

	internal Skin defaultSkin;

	internal ExposedList<EventData> events;

	internal ExposedList<Animation> animations;

	internal ExposedList<IkConstraintData> ikConstraints;

	internal ExposedList<TransformConstraintData> transformConstraints;

	internal ExposedList<PathConstraintData> pathConstraints;

	internal float x;

	internal float y;

	internal float width;

	internal float height;

	internal string version;

	internal string hash;

	internal float fps;

	internal string imagesPath;

	internal string audioPath;

	public ExposedList<BoneData> Bones => null;

	public ExposedList<SlotData> Slots => null;

	public ExposedList<Skin> Skins => null;

	public Skin DefaultSkin => null;

	public ExposedList<Animation> Animations => null;

	public ExposedList<IkConstraintData> IkConstraints => null;

	public ExposedList<TransformConstraintData> TransformConstraints => null;

	public BoneData FindBone(string boneName)
	{
		return null;
	}

	public SlotData FindSlot(string slotName)
	{
		return null;
	}

	public Skin FindSkin(string skinName)
	{
		return null;
	}

	public EventData FindEvent(string eventDataName)
	{
		return null;
	}

	public Animation FindAnimation(string animationName)
	{
		return null;
	}

	public IkConstraintData FindIkConstraint(string constraintName)
	{
		return null;
	}

	public TransformConstraintData FindTransformConstraint(string constraintName)
	{
		return null;
	}

	public PathConstraintData FindPathConstraint(string constraintName)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
