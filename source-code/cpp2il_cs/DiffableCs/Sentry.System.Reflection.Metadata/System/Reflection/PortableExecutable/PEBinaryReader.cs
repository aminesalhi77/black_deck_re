namespace System.Reflection.PortableExecutable;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct PEBinaryReader
{
	private readonly long _startOffset; //Field offset: 0x0
	private readonly long _maxOffset; //Field offset: 0x8
	private readonly BinaryReader _reader; //Field offset: 0x10

	public int CurrentOffset
	{
		 get { } //Length: 68
	}

	public PEBinaryReader(Stream stream, int size) { }

	private void CheckBounds(uint count) { }

	private void CheckBounds(long startPosition, int count) { }

	public int get_CurrentOffset() { }

	public byte ReadByte() { }

	public Byte[] ReadBytes(int count) { }

	public short ReadInt16() { }

	public int ReadInt32() { }

	public string ReadNullPaddedUTF8(int byteCount) { }

	public ushort ReadUInt16() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	public void Seek(int offset) { }

}

