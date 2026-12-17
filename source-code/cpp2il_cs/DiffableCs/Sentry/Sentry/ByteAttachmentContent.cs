namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class ByteAttachmentContent : IAttachmentContent
{
	private readonly Byte[] _bytes; //Field offset: 0x10

	public ByteAttachmentContent(Byte[] bytes) { }

	public override Stream GetStream() { }

}

