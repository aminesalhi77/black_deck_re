namespace PlayFab.ClientModels;

public class GetPurchaseRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string OrderId; //Field offset: 0x18

	public GetPurchaseRequest() { }

}

