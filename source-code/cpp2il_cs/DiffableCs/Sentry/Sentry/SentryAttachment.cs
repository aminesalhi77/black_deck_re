namespace Sentry;

[DebuggerDisplay("{FileName}")]
[Nullable(0)]
[NullableContext(1)]
public class SentryAttachment
{
	[CompilerGenerated]
	private readonly AttachmentType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IAttachmentContent <Content>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <FileName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <ContentType>k__BackingField; //Field offset: 0x28

	public IAttachmentContent Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string ContentType
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string FileName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AttachmentType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SentryAttachment(AttachmentType type, IAttachmentContent content, string fileName, string contentType) { }

	[CompilerGenerated]
	public IAttachmentContent get_Content() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_ContentType() { }

	[CompilerGenerated]
	public string get_FileName() { }

	[CompilerGenerated]
	public AttachmentType get_Type() { }

}

