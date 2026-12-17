namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal struct BlobReader
{
	private static readonly Char[] s_nullCharArray; //Field offset: 0x0
	private static readonly UInt32[] s_corEncodeTokenArray; //Field offset: 0x8
	private readonly MemoryBlock _block; //Field offset: 0x0
	private readonly Byte* _endPointer; //Field offset: 0x10
	private Byte* _currentPointer; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 8
	}

	public int Offset
	{
		 get { } //Length: 16
		 set { } //Length: 40
	}

	public int RemainingBytes
	{
		 get { } //Length: 16
	}

	private static BlobReader() { }

	public BlobReader(Byte* buffer, int length) { }

	internal BlobReader(MemoryBlock block) { }

	private void CheckBounds(int offset, int byteCount) { }

	public int get_Length() { }

	public int get_Offset() { }

	public int get_RemainingBytes() { }

	private Byte* GetCurrentPointerAndAdvance(int length) { }

	private Byte* GetCurrentPointerAndAdvance1() { }

	internal MemoryBlock GetMemoryBlockAt(int offset, int length) { }

	public BlobHandle ReadBlobHandle() { }

	public byte ReadByte() { }

	[NullableContext(1)]
	public Byte[] ReadBytes(int byteCount) { }

	public int ReadCompressedInteger() { }

	private int ReadCompressedIntegerOrInvalid() { }

	public int ReadCompressedSignedInteger() { }

	public Guid ReadGuid() { }

	public short ReadInt16() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public ushort ReadUInt16() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	[NullableContext(1)]
	public string ReadUTF8(int byteCount) { }

	[NullableContext(1)]
	internal string ReadUtf8NullTerminated() { }

	public void Reset() { }

	public void set_Offset(int value) { }

	internal bool TryAlign(byte alignment) { }

	public bool TryReadCompressedInteger(out int value) { }

	public bool TryReadCompressedSignedInteger(out int value) { }

}

