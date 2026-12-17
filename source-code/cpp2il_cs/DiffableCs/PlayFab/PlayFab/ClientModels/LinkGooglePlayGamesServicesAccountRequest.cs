namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkGooglePlayGamesServicesAccountRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> ForceLink; //Field offset: 0x20
	public string ServerAuthCode; //Field offset: 0x28

	public LinkGooglePlayGamesServicesAccountRequest() { }

}

