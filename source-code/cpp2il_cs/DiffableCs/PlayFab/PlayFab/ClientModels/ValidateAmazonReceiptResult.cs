namespace PlayFab.ClientModels;

public class ValidateAmazonReceiptResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateAmazonReceiptResult() { }

}

