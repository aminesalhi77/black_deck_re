namespace MoreMountains.FeedbacksForThirdParty;

[Nullable(0)]
[NullableContext(1)]
public class NVMetadata
{
	public string editor; //Field offset: 0x10
	public string author; //Field offset: 0x18
	public string source; //Field offset: 0x20
	public string project; //Field offset: 0x28
	public List<String> tags; //Field offset: 0x30
	public string description; //Field offset: 0x38

	public NVMetadata() { }

}

