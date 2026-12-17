namespace Google.Protobuf;

internal struct WriteBufferHelper
{
	private IBufferWriter<Byte> bufferWriter; //Field offset: 0x0
	private CodedOutputStream codedOutputStream; //Field offset: 0x8

	public CodedOutputStream CodedOutputStream
	{
		 get { } //Length: 8
	}

	public static void CheckNoSpaceLeft(ref WriterInternalState state) { }

	public static void Flush(ref Span<Byte>& buffer, ref WriterInternalState state) { }

	public CodedOutputStream get_CodedOutputStream() { }

	public static int GetSpaceLeft(ref WriterInternalState state) { }

	public static void Initialize(CodedOutputStream codedOutputStream, out WriteBufferHelper instance) { }

	public static void Initialize(IBufferWriter<Byte> bufferWriter, out WriteBufferHelper instance, out Span<Byte>& buffer) { }

	public static void RefreshBuffer(ref Span<Byte>& buffer, ref WriterInternalState state) { }

}

