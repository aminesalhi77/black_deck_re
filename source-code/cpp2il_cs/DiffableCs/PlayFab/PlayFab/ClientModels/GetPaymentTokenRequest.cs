namespace PlayFab.ClientModels;

public class GetPaymentTokenRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string TokenProvider; //Field offset: 0x18

	public GetPaymentTokenRequest() { }

}

