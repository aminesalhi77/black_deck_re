namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryHint
{
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly List<SentryAttachment> _attachments; //Field offset: 0x18

	public ICollection<SentryAttachment> Attachments
	{
		 get { } //Length: 8
	}

	public SentryHint() { }

	[NullableContext(2)]
	internal SentryHint(SentryOptions options) { }

	public void AddAttachment(Byte[] data, string fileName, AttachmentType type = 0, string contentType = null) { }

	internal void AddAttachmentsFromScope(Scope scope) { }

	public ICollection<SentryAttachment> get_Attachments() { }

}

