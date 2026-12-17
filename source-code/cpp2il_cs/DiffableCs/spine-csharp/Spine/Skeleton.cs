namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class Skeleton
{
	internal SkeletonData data; //Field offset: 0x10
	internal ExposedList<Bone> bones; //Field offset: 0x18
	internal ExposedList<Slot> slots; //Field offset: 0x20
	internal ExposedList<Slot> drawOrder; //Field offset: 0x28
	internal ExposedList<IkConstraint> ikConstraints; //Field offset: 0x30
	internal ExposedList<TransformConstraint> transformConstraints; //Field offset: 0x38
	internal ExposedList<PathConstraint> pathConstraints; //Field offset: 0x40
	internal ExposedList<IUpdatable> updateCache; //Field offset: 0x48
	internal Skin skin; //Field offset: 0x50
	internal float r; //Field offset: 0x58
	internal float g; //Field offset: 0x5C
	internal float b; //Field offset: 0x60
	internal float a; //Field offset: 0x64
	private float scaleX; //Field offset: 0x68
	private float scaleY; //Field offset: 0x6C
	internal float x; //Field offset: 0x70
	internal float y; //Field offset: 0x74

	public float A
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float B
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ExposedList<Bone> Bones
	{
		 get { } //Length: 8
	}

	public SkeletonData Data
	{
		 get { } //Length: 8
	}

	public ExposedList<Slot> DrawOrder
	{
		 get { } //Length: 8
	}

	public float G
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ExposedList<IkConstraint> IkConstraints
	{
		 get { } //Length: 8
	}

	public float R
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Bone RootBone
	{
		 get { } //Length: 64
	}

	public float ScaleX
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float ScaleY
	{
		 get { } //Length: 92
		 set { } //Length: 8
	}

	public Skin Skin
	{
		 get { } //Length: 8
	}

	public ExposedList<Slot> Slots
	{
		 get { } //Length: 8
	}

	public ExposedList<TransformConstraint> TransformConstraints
	{
		 get { } //Length: 8
	}

	public Skeleton(SkeletonData data) { }

	public Bone FindBone(string boneName) { }

	public Slot FindSlot(string slotName) { }

	public float get_A() { }

	public float get_B() { }

	public ExposedList<Bone> get_Bones() { }

	public SkeletonData get_Data() { }

	public ExposedList<Slot> get_DrawOrder() { }

	public float get_G() { }

	public ExposedList<IkConstraint> get_IkConstraints() { }

	public float get_R() { }

	public Bone get_RootBone() { }

	public float get_ScaleX() { }

	public float get_ScaleY() { }

	public Skin get_Skin() { }

	public ExposedList<Slot> get_Slots() { }

	public ExposedList<TransformConstraint> get_TransformConstraints() { }

	public Attachment GetAttachment(int slotIndex, string attachmentName) { }

	public void set_A(float value) { }

	public void set_B(float value) { }

	public void set_G(float value) { }

	public void set_R(float value) { }

	public void set_ScaleX(float value) { }

	public void set_ScaleY(float value) { }

	public void SetBonesToSetupPose() { }

	public void SetSkin(string skinName) { }

	public void SetSkin(Skin newSkin) { }

	public void SetSlotsToSetupPose() { }

	public void SetToSetupPose() { }

	private void SortBone(Bone bone) { }

	private void SortIkConstraint(IkConstraint constraint) { }

	private void SortPathConstraint(PathConstraint constraint) { }

	private void SortPathConstraintAttachment(Skin skin, int slotIndex, Bone slotBone) { }

	private void SortPathConstraintAttachment(Attachment attachment, Bone slotBone) { }

	private static void SortReset(ExposedList<Bone> bones) { }

	private void SortTransformConstraint(TransformConstraint constraint) { }

	public void UpdateCache() { }

	public void UpdateWorldTransform() { }

}

