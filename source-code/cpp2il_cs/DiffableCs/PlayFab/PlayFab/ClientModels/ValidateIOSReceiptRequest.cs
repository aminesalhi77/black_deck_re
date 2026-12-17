namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateIOSReceiptRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public int PurchasePrice; //Field offset: 0x30
	public string ReceiptData; //Field offset: 0x38

	public ValidateIOSReceiptRequest() { }

}

