namespace PlayFab.ClientModels;

public class GetTitlePublicKeyResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string RSAPublicKey; //Field offset: 0x20

	public GetTitlePublicKeyResult() { }

}

