namespace PlayFab.EconomyModels;

public class GetMicrosoftStoreAccessTokensRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetMicrosoftStoreAccessTokensRequest() { }

}

