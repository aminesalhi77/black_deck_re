using System.IO;

namespace Sentry;

public class ByteAttachmentContent : IAttachmentContent
{
	private readonly byte[] _bytes;

	public ByteAttachmentContent(byte[] bytes)
	{
	}

	public Stream GetStream()
	{
		return null;
	}
}
