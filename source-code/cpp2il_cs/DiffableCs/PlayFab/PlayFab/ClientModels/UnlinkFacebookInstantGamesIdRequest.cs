namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UnlinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string FacebookInstantGamesId; //Field offset: 0x20

	public UnlinkFacebookInstantGamesIdRequest() { }

}

