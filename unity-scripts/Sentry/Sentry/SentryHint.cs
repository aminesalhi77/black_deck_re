using System.Collections.Generic;

namespace Sentry;

public class SentryHint
{
	private readonly SentryOptions? _options;

	private readonly List<SentryAttachment> _attachments;

	public ICollection<SentryAttachment> Attachments => null;

	public SentryHint()
	{
	}

	internal SentryHint(SentryOptions? options)
	{
	}

	internal void AddAttachmentsFromScope(Scope scope)
	{
	}

	public void AddAttachment(byte[] data, string fileName, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}
}
