namespace Google.Protobuf;

public sealed class CodedOutputStream : IDisposable
{
	internal sealed class OutOfSpaceException : IOException
	{

		internal OutOfSpaceException() { }

	}

	public static readonly int DefaultBufferSize; //Field offset: 0x0
	private readonly bool leaveOpen; //Field offset: 0x10
	private readonly Byte[] buffer; //Field offset: 0x18
	private WriterInternalState state; //Field offset: 0x20
	private readonly Stream output; //Field offset: 0x38
	[CompilerGenerated]
	private bool <Deterministic>k__BackingField; //Field offset: 0x40

	public bool Deterministic
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal Byte[] InternalBuffer
	{
		internal get { } //Length: 8
	}

	internal Stream InternalOutputStream
	{
		internal get { } //Length: 8
	}

	internal WriterInternalState InternalState
	{
		internal get { } //Length: 8
	}

	private static CodedOutputStream() { }

	private CodedOutputStream(Byte[] buffer, int offset, int length) { }

	public CodedOutputStream(Byte[] flatArray) { }

	public CodedOutputStream(Stream output, int bufferSize, bool leaveOpen) { }

	private CodedOutputStream(Stream output, Byte[] buffer, bool leaveOpen) { }

	public CodedOutputStream(Stream output) { }

	public void CheckNoSpaceLeft() { }

	public static int ComputeBytesSize(ByteString value) { }

	public static int ComputeEnumSize(int value) { }

	public static int ComputeFixed32Size(uint value) { }

	public static int ComputeFixed64Size(ulong value) { }

	public static int ComputeInt32Size(int value) { }

	public static int ComputeInt64Size(long value) { }

	public static int ComputeLengthSize(int length) { }

	public static int ComputeMessageSize(IMessage value) { }

	public static int ComputeRawVarint32Size(uint value) { }

	public static int ComputeRawVarint64Size(ulong value) { }

	public static int ComputeStringSize(string value) { }

	public static int ComputeTagSize(int fieldNumber) { }

	public static int ComputeUInt32Size(uint value) { }

	public static int ComputeUInt64Size(ulong value) { }

	public override void Dispose() { }

	public void Flush() { }

	[CompilerGenerated]
	public bool get_Deterministic() { }

	internal Byte[] get_InternalBuffer() { }

	internal Stream get_InternalOutputStream() { }

	internal WriterInternalState get_InternalState() { }

	public void WriteRawMessage(IMessage value) { }

}

