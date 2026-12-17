namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkPSNAccountRequest : PlayFabRequestCommon
{
	public string AuthCode; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<Boolean> ForceLink; //Field offset: 0x28
	public Nullable<Int32> IssuerId; //Field offset: 0x2C
	public string RedirectUri; //Field offset: 0x38

	public LinkPSNAccountRequest() { }

}

