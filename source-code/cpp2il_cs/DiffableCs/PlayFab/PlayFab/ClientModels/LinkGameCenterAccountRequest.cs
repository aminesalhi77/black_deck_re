namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkGameCenterAccountRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> ForceLink; //Field offset: 0x20
	public string GameCenterId; //Field offset: 0x28
	public string PublicKeyUrl; //Field offset: 0x30
	public string Salt; //Field offset: 0x38
	public string Signature; //Field offset: 0x40
	public string Timestamp; //Field offset: 0x48

	public LinkGameCenterAccountRequest() { }

}

