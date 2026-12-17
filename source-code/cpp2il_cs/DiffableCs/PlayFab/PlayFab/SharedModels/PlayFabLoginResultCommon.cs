namespace PlayFab.SharedModels;

public class PlayFabLoginResultCommon : PlayFabResultCommon
{
	[Nullable(1)]
	public PlayFabAuthenticationContext AuthenticationContext; //Field offset: 0x20

	public PlayFabLoginResultCommon() { }

}

