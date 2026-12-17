namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogItemContainerInfo : PlayFabBaseModel
{
	public List<String> ItemContents; //Field offset: 0x10
	public string KeyItemId; //Field offset: 0x18
	public List<String> ResultTableContents; //Field offset: 0x20
	public Dictionary<String, UInt32> VirtualCurrencyContents; //Field offset: 0x28

	public CatalogItemContainerInfo() { }

}

