namespace PlayFab.ClientModels;

public class GetPhotonAuthenticationTokenRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string PhotonApplicationId; //Field offset: 0x18

	public GetPhotonAuthenticationTokenRequest() { }

}

