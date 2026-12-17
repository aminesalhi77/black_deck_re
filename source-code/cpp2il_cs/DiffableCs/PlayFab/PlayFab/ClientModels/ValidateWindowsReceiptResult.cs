namespace PlayFab.ClientModels;

public class ValidateWindowsReceiptResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateWindowsReceiptResult() { }

}

