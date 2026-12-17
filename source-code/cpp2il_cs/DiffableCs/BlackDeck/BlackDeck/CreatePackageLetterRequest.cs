namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CreatePackageLetterRequest : BaseRequest<CreatePackageLetterRequest, CretePackageLetterResult>, IHasSourceData
{
	public string LetterId; //Field offset: 0x48
	public string PackageId; //Field offset: 0x50
	public DateTime Time; //Field offset: 0x58
	public MailLetterConfig LetterConfig; //Field offset: 0x60
	[CompilerGenerated]
	private SourceData <Source>k__BackingField; //Field offset: 0x68

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CreatePackageLetterRequest() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

	[CompilerGenerated]
	public void set_Source(SourceData value) { }

}

