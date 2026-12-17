namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogItemBundleInfo : PlayFabBaseModel
{
	public List<String> BundledItems; //Field offset: 0x10
	public List<String> BundledResultTables; //Field offset: 0x18
	public Dictionary<String, UInt32> BundledVirtualCurrencies; //Field offset: 0x20

	public CatalogItemBundleInfo() { }

}

