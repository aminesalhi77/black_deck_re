namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class Skin
{
	[Nullable(0)]
	internal struct SkinEntry
	{
		internal readonly int slotIndex; //Field offset: 0x0
		internal readonly string name; //Field offset: 0x8
		internal readonly Attachment attachment; //Field offset: 0x10

		public Attachment Attachment
		{
			 get { } //Length: 8
		}

		public string Name
		{
			 get { } //Length: 8
		}

		public int SlotIndex
		{
			 get { } //Length: 8
		}

		public SkinEntry(int slotIndex, string name, Attachment attachment) { }

		public Attachment get_Attachment() { }

		public string get_Name() { }

		public int get_SlotIndex() { }

	}

	[Nullable(0)]
	private struct SkinKey
	{
		internal readonly int slotIndex; //Field offset: 0x0
		internal readonly string name; //Field offset: 0x8
		internal readonly int hashCode; //Field offset: 0x10

		public SkinKey(int slotIndex, string name) { }

	}

	[NullableContext(0)]
	private class SkinKeyComparer : IEqualityComparer<SkinKey>
	{
		[Nullable(1)]
		internal static readonly SkinKeyComparer Instance; //Field offset: 0x0

		private static SkinKeyComparer() { }

		public SkinKeyComparer() { }

		private override bool System.Collections.Generic.IEqualityComparer<Spine.Skin.SkinKey>.Equals(SkinKey e1, SkinKey e2) { }

		private override int System.Collections.Generic.IEqualityComparer<Spine.Skin.SkinKey>.GetHashCode(SkinKey e) { }

	}

	internal string name; //Field offset: 0x10
	private Dictionary<SkinKey, SkinEntry> attachments; //Field offset: 0x18
	internal readonly ExposedList<BoneData> bones; //Field offset: 0x20
	internal readonly ExposedList<ConstraintData> constraints; //Field offset: 0x28

	public ICollection<SkinEntry> Attachments
	{
		 get { } //Length: 80
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public Skin(string name) { }

	internal void AttachAll(Skeleton skeleton, Skin oldSkin) { }

	public ICollection<SkinEntry> get_Attachments() { }

	public string get_Name() { }

	public Attachment GetAttachment(int slotIndex, string name) { }

	public void GetAttachments(int slotIndex, List<SkinEntry> attachments) { }

	public void SetAttachment(int slotIndex, string name, Attachment attachment) { }

	public virtual string ToString() { }

}

