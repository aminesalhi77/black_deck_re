namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
internal sealed class BufferSegment : ReadOnlySequenceSegment<Byte>
{
	private IMemoryOwner<Byte> _memoryOwner; //Field offset: 0x30
	private Byte[] _array; //Field offset: 0x38
	private BufferSegment _next; //Field offset: 0x40
	private int _end; //Field offset: 0x48
	[CompilerGenerated]
	private Memory<Byte> <AvailableMemory>k__BackingField; //Field offset: 0x50

	[Nullable(0)]
	public private Memory<Byte> AvailableMemory
	{
		[CompilerGenerated]
		[NullableContext(0)]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public int End
	{
		 get { } //Length: 8
		 set { } //Length: 240
	}

	public int Length
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public BufferSegment NextSegment
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 88
	}

	public BufferSegment() { }

	[CompilerGenerated]
	[NullableContext(0)]
	public Memory<Byte> get_AvailableMemory() { }

	public int get_End() { }

	public int get_Length() { }

	[NullableContext(2)]
	public BufferSegment get_NextSegment() { }

	internal static long GetLength(BufferSegment startSegment, int startIndex, BufferSegment endSegment, int endIndex) { }

	internal static long GetLength(long startPosition, BufferSegment endSegment, int endIndex) { }

	public void Reset() { }

	public void ResetMemory() { }

	[CompilerGenerated]
	private void set_AvailableMemory(Memory<Byte> value) { }

	public void set_End(int value) { }

	[NullableContext(2)]
	public void set_NextSegment(BufferSegment value) { }

	public void SetNext(BufferSegment segment) { }

	public void SetOwnedMemory(IMemoryOwner<Byte> memoryOwner) { }

	public void SetOwnedMemory(Byte[] arrayPoolBuffer) { }

}

