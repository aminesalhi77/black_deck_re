using System.Collections.Generic;

namespace Spine;

public abstract class SkeletonLoader
{
	protected class LinkedMesh
	{
		internal string parent;

		internal string skin;

		internal int slotIndex;

		internal MeshAttachment mesh;

		internal bool inheritTimelines;

		public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, string parent, bool inheritTimelines)
		{
		}
	}

	protected readonly AttachmentLoader attachmentLoader;

	protected float scale;

	protected readonly List<LinkedMesh> linkedMeshes;

	public float Scale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public SkeletonLoader(AttachmentLoader attachmentLoader)
	{
	}
}
