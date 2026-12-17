namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string FacebookInstantGamesSignature; //Field offset: 0x20
	public Nullable<Boolean> ForceLink; //Field offset: 0x28

	public LinkFacebookInstantGamesIdRequest() { }

}

