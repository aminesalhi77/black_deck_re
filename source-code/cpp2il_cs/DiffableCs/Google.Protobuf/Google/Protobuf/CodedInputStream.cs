namespace Google.Protobuf;

public sealed class CodedInputStream : IDisposable
{
	private readonly bool leaveOpen; //Field offset: 0x10
	private readonly Byte[] buffer; //Field offset: 0x18
	private readonly Stream input; //Field offset: 0x20
	private ParserInternalState state; //Field offset: 0x28

	internal bool DiscardUnknownFields
	{
		internal set { } //Length: 12
	}

	internal ExtensionRegistry ExtensionRegistry
	{
		internal set { } //Length: 8
	}

	internal Byte[] InternalBuffer
	{
		internal get { } //Length: 8
	}

	internal Stream InternalInputStream
	{
		internal get { } //Length: 8
	}

	internal ParserInternalState InternalState
	{
		internal get { } //Length: 8
	}

	public CodedInputStream(Byte[] buffer) { }

	public CodedInputStream(Byte[] buffer, int offset, int length) { }

	public CodedInputStream(Stream input) { }

	public CodedInputStream(Stream input, bool leaveOpen) { }

	internal CodedInputStream(Stream input, Byte[] buffer, int bufferPos, int bufferSize, bool leaveOpen) { }

	internal void CheckReadEndOfStreamTag() { }

	public override void Dispose() { }

	internal Byte[] get_InternalBuffer() { }

	internal Stream get_InternalInputStream() { }

	internal ParserInternalState get_InternalState() { }

	public void ReadRawMessage(IMessage message) { }

	internal void set_DiscardUnknownFields(bool value) { }

	internal void set_ExtensionRegistry(ExtensionRegistry value) { }

}

