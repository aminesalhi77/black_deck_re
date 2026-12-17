namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateGooglePlayPurchaseRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public Nullable<UInt32> PurchasePrice; //Field offset: 0x30
	public string ReceiptJson; //Field offset: 0x38
	public string Signature; //Field offset: 0x40

	public ValidateGooglePlayPurchaseRequest() { }

}

