namespace PlayFab.ClientModels;

public class ValidateGooglePlayPurchaseResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateGooglePlayPurchaseResult() { }

}

