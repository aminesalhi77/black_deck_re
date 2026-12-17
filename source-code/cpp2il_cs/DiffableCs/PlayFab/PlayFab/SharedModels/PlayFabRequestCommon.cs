namespace PlayFab.SharedModels;

public class PlayFabRequestCommon : PlayFabBaseModel
{
	[Nullable(1)]
	public PlayFabAuthenticationContext AuthenticationContext; //Field offset: 0x10

	public PlayFabRequestCommon() { }

}

