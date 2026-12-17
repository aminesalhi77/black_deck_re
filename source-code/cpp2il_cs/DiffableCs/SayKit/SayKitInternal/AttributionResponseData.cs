namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class AttributionResponseData
{
	[CompilerGenerated]
	private string <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Creative>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Campaign>k__BackingField; //Field offset: 0x20

	[JsonProperty("campaign")]
	public string Campaign
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("creative")]
	public string Creative
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("status")]
	public string Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AttributionResponseData(string status, string creative, string campaign) { }

	[CompilerGenerated]
	public string get_Campaign() { }

	[CompilerGenerated]
	public string get_Creative() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public void set_Campaign(string value) { }

	[CompilerGenerated]
	public void set_Creative(string value) { }

	[CompilerGenerated]
	public void set_Status(string value) { }

}

