namespace PlayFab.MultiplayerModels;

public class GetContainerRegistryCredentialsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetContainerRegistryCredentialsRequest() { }

}

