namespace Google.Protobuf;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct ParseContext
{
	internal ReadOnlySpan<Byte> buffer; //Field offset: 0x0
	internal ParserInternalState state; //Field offset: 0x10

	internal bool DiscardUnknownFields
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	internal ExtensionRegistry ExtensionRegistry
	{
		internal get { } //Length: 8
		internal set { } //Length: 8
	}

	internal uint LastTag
	{
		internal get { } //Length: 8
	}

	internal void CopyStateTo(CodedInputStream input) { }

	internal bool get_DiscardUnknownFields() { }

	internal ExtensionRegistry get_ExtensionRegistry() { }

	internal uint get_LastTag() { }

	internal static void Initialize(CodedInputStream input, out ParseContext ctx) { }

	internal static void Initialize(ReadOnlySequence<Byte> input, out ParseContext ctx) { }

	internal static void Initialize(ReadOnlySequence<Byte> input, int recursionLimit, out ParseContext ctx) { }

	internal void LoadStateFrom(CodedInputStream input) { }

	public bool ReadBool() { }

	public ByteString ReadBytes() { }

	public double ReadDouble() { }

	public int ReadEnum() { }

	public uint ReadFixed32() { }

	public ulong ReadFixed64() { }

	public float ReadFloat() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public int ReadLength() { }

	public void ReadMessage(IMessage message) { }

	public string ReadString() { }

	public uint ReadTag() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	internal void set_DiscardUnknownFields(bool value) { }

	internal void set_ExtensionRegistry(ExtensionRegistry value) { }

}

