namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class SkeletonBinary : SkeletonLoader
{
	[Nullable(0)]
	public class SkeletonInput
	{
		private Byte[] chars; //Field offset: 0x10
		private Byte[] bytesBigEndian; //Field offset: 0x18
		internal String[] strings; //Field offset: 0x20
		private Stream input; //Field offset: 0x28

		public SkeletonInput(Stream input) { }

		public int Read() { }

		public bool ReadBoolean() { }

		public byte ReadByte() { }

		public float ReadFloat() { }

		public void ReadFully(Byte[] buffer, int offset, int length) { }

		public int ReadInt() { }

		public int ReadInt(bool optimizePositive) { }

		public long ReadLong() { }

		public sbyte ReadSByte() { }

		public string ReadString() { }

		public string ReadStringRef() { }

	}

	[Nullable(0)]
	public class Vertices
	{
		public Int32[] bones; //Field offset: 0x10
		public Single[] vertices; //Field offset: 0x18

		public Vertices() { }

	}

	public static readonly TransformMode[] TransformModeValues; //Field offset: 0x0

	private static SkeletonBinary() { }

	public SkeletonBinary(AttachmentLoader attachmentLoader) { }

	private Animation ReadAnimation(string name, SkeletonInput input, SkeletonData skeletonData) { }

	private Attachment ReadAttachment(SkeletonInput input, SkeletonData skeletonData, Skin skin, int slotIndex, string attachmentName, bool nonessential) { }

	private Single[] ReadFloatArray(SkeletonInput input, int n, float scale) { }

	private Sequence ReadSequence(SkeletonInput input) { }

	private Int32[] ReadShortArray(SkeletonInput input) { }

	public SkeletonData ReadSkeletonData(Stream file) { }

	private Skin ReadSkin(SkeletonInput input, SkeletonData skeletonData, bool defaultSkin, bool nonessential) { }

	private Timeline ReadTimeline(SkeletonInput input, CurveTimeline1 timeline, float scale) { }

	private Timeline ReadTimeline(SkeletonInput input, CurveTimeline2 timeline, float scale) { }

	private Vertices ReadVertices(SkeletonInput input, int vertexCount) { }

	private void SetBezier(SkeletonInput input, CurveTimeline timeline, int bezier, int frame, int value, float time1, float time2, float value1, float value2, float scale) { }

}

