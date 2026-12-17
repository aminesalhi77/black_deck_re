namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public abstract class SkeletonLoader
{
	[Nullable(0)]
	internal class LinkedMesh
	{
		internal string parent; //Field offset: 0x10
		internal string skin; //Field offset: 0x18
		internal int slotIndex; //Field offset: 0x20
		internal MeshAttachment mesh; //Field offset: 0x28
		internal bool inheritTimelines; //Field offset: 0x30

		public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, string parent, bool inheritTimelines) { }

	}

	protected readonly AttachmentLoader attachmentLoader; //Field offset: 0x10
	protected float scale; //Field offset: 0x18
	protected readonly List<LinkedMesh> linkedMeshes; //Field offset: 0x20

	public float Scale
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public SkeletonLoader(AttachmentLoader attachmentLoader) { }

	public float get_Scale() { }

	public void set_Scale(float value) { }

}

