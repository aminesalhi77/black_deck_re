namespace PlayFab.ClientModels;

public class UnlinkGooglePlayGamesServicesAccountRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public UnlinkGooglePlayGamesServicesAccountRequest() { }

}

