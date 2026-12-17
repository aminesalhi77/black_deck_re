namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class SkeletonData
{
	internal string name; //Field offset: 0x10
	internal ExposedList<BoneData> bones; //Field offset: 0x18
	internal ExposedList<SlotData> slots; //Field offset: 0x20
	internal ExposedList<Skin> skins; //Field offset: 0x28
	internal Skin defaultSkin; //Field offset: 0x30
	internal ExposedList<EventData> events; //Field offset: 0x38
	internal ExposedList<Animation> animations; //Field offset: 0x40
	internal ExposedList<IkConstraintData> ikConstraints; //Field offset: 0x48
	internal ExposedList<TransformConstraintData> transformConstraints; //Field offset: 0x50
	internal ExposedList<PathConstraintData> pathConstraints; //Field offset: 0x58
	internal float x; //Field offset: 0x60
	internal float y; //Field offset: 0x64
	internal float width; //Field offset: 0x68
	internal float height; //Field offset: 0x6C
	internal string version; //Field offset: 0x70
	internal string hash; //Field offset: 0x78
	internal float fps; //Field offset: 0x80
	internal string imagesPath; //Field offset: 0x88
	internal string audioPath; //Field offset: 0x90

	public ExposedList<Animation> Animations
	{
		 get { } //Length: 8
	}

	public ExposedList<BoneData> Bones
	{
		 get { } //Length: 8
	}

	public Skin DefaultSkin
	{
		 get { } //Length: 8
	}

	public ExposedList<IkConstraintData> IkConstraints
	{
		 get { } //Length: 8
	}

	public ExposedList<Skin> Skins
	{
		 get { } //Length: 8
	}

	public ExposedList<SlotData> Slots
	{
		 get { } //Length: 8
	}

	public ExposedList<TransformConstraintData> TransformConstraints
	{
		 get { } //Length: 8
	}

	public SkeletonData() { }

	public Animation FindAnimation(string animationName) { }

	public BoneData FindBone(string boneName) { }

	public EventData FindEvent(string eventDataName) { }

	public IkConstraintData FindIkConstraint(string constraintName) { }

	public PathConstraintData FindPathConstraint(string constraintName) { }

	public Skin FindSkin(string skinName) { }

	public SlotData FindSlot(string slotName) { }

	public TransformConstraintData FindTransformConstraint(string constraintName) { }

	public ExposedList<Animation> get_Animations() { }

	public ExposedList<BoneData> get_Bones() { }

	public Skin get_DefaultSkin() { }

	public ExposedList<IkConstraintData> get_IkConstraints() { }

	public ExposedList<Skin> get_Skins() { }

	public ExposedList<SlotData> get_Slots() { }

	public ExposedList<TransformConstraintData> get_TransformConstraints() { }

	public virtual string ToString() { }

}

