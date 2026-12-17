using System.Collections.Generic;

namespace Spine;

public class Skin
{
	public struct SkinEntry(int slotIndex, string name, Attachment attachment)
	{
		internal readonly int slotIndex = 0;

		internal readonly string name = null;

		internal readonly Attachment attachment = null;

		public int SlotIndex => 0;

		public string Name => null;

		public Attachment Attachment => null;
	}

	private struct SkinKey(int slotIndex, string name)
	{
		internal readonly int slotIndex = 0;

		internal readonly string name = null;

		internal readonly int hashCode = 0;
	}

	private class SkinKeyComparer : IEqualityComparer<SkinKey>
	{
		internal static readonly SkinKeyComparer Instance;

		bool IEqualityComparer<SkinKey>.Equals(SkinKey e1, SkinKey e2)
		{
			return false;
		}

		int IEqualityComparer<SkinKey>.GetHashCode(SkinKey e)
		{
			return 0;
		}
	}

	internal string name;

	private Dictionary<SkinKey, SkinEntry> attachments;

	internal readonly ExposedList<BoneData> bones;

	internal readonly ExposedList<ConstraintData> constraints;

	public string Name => null;

	public ICollection<SkinEntry> Attachments => null;

	public Skin(string name)
	{
	}

	public void SetAttachment(int slotIndex, string name, Attachment attachment)
	{
	}

	public Attachment GetAttachment(int slotIndex, string name)
	{
		return null;
	}

	public void GetAttachments(int slotIndex, List<SkinEntry> attachments)
	{
	}

	public override string ToString()
	{
		return null;
	}

	internal void AttachAll(Skeleton skeleton, Skin oldSkin)
	{
	}
}
