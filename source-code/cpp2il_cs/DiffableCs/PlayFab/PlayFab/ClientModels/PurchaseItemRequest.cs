namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseItemRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public string ItemId; //Field offset: 0x30
	public int Price; //Field offset: 0x38
	public string StoreId; //Field offset: 0x40
	public string VirtualCurrency; //Field offset: 0x48

	public PurchaseItemRequest() { }

}

