namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class StartPurchaseResult : PlayFabResultCommon
{
	public List<CartItem> Contents; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public List<PaymentOption> PaymentOptions; //Field offset: 0x30
	public Dictionary<String, Int32> VirtualCurrencyBalances; //Field offset: 0x38

	public StartPurchaseResult() { }

}

