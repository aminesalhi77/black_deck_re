namespace PlayFab.EconomyModels;

public class GetMicrosoftStoreAccessTokensResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string CollectionsAccessToken; //Field offset: 0x20
	public DateTime CollectionsAccessTokenExpirationDate; //Field offset: 0x28

	public GetMicrosoftStoreAccessTokensResponse() { }

}

