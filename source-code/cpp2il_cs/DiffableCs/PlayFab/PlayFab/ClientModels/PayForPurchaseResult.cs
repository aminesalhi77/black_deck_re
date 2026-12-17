namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PayForPurchaseResult : PlayFabResultCommon
{
	public uint CreditApplied; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public string ProviderData; //Field offset: 0x30
	public string ProviderToken; //Field offset: 0x38
	public string PurchaseConfirmationPageURL; //Field offset: 0x40
	public string PurchaseCurrency; //Field offset: 0x48
	public uint PurchasePrice; //Field offset: 0x50
	public Nullable<TransactionStatus> Status; //Field offset: 0x54
	public Dictionary<String, Int32> VCAmount; //Field offset: 0x60
	public Dictionary<String, Int32> VirtualCurrency; //Field offset: 0x68

	public PayForPurchaseResult() { }

}

