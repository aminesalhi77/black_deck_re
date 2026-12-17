namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateAmazonReceiptRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public int PurchasePrice; //Field offset: 0x30
	public string ReceiptId; //Field offset: 0x38
	public string UserId; //Field offset: 0x40

	public ValidateAmazonReceiptRequest() { }

}

