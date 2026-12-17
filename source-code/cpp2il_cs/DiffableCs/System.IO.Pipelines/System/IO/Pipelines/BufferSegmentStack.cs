namespace System.IO.Pipelines;

internal struct BufferSegmentStack
{
	[IsReadOnly]
	private struct SegmentAsValueType
	{
		private readonly BufferSegment _value; //Field offset: 0x0

		private SegmentAsValueType(BufferSegment value) { }

		public static SegmentAsValueType op_Implicit(BufferSegment s) { }

		public static BufferSegment op_Implicit(SegmentAsValueType s) { }

	}

	private SegmentAsValueType[] _array; //Field offset: 0x0
	private int _size; //Field offset: 0x8

	public int Count
	{
		 get { } //Length: 8
	}

	public BufferSegmentStack(int size) { }

	public int get_Count() { }

	[NullableContext(1)]
	public void Push(BufferSegment item) { }

	private void PushWithResize(BufferSegment item) { }

	[NullableContext(2)]
	public bool TryPop(out BufferSegment result) { }

}

