namespace PlayFab.ClientModels;

public class GetPhotonAuthenticationTokenResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string PhotonCustomAuthenticationToken; //Field offset: 0x20

	public GetPhotonAuthenticationTokenResult() { }

}

