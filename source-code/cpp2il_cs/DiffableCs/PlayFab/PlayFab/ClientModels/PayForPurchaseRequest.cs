namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PayForPurchaseRequest : PlayFabRequestCommon
{
	public string Currency; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public string ProviderName; //Field offset: 0x30
	public string ProviderTransactionId; //Field offset: 0x38

	public PayForPurchaseRequest() { }

}

