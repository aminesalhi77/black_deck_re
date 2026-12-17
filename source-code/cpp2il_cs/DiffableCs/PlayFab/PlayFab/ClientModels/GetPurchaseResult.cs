namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPurchaseResult : PlayFabResultCommon
{
	public string OrderId; //Field offset: 0x20
	public string PaymentProvider; //Field offset: 0x28
	public DateTime PurchaseDate; //Field offset: 0x30
	public string TransactionId; //Field offset: 0x38
	public string TransactionStatus; //Field offset: 0x40

	public GetPurchaseResult() { }

}

