namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateWindowsReceiptRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public uint PurchasePrice; //Field offset: 0x30
	public string Receipt; //Field offset: 0x38

	public ValidateWindowsReceiptRequest() { }

}

