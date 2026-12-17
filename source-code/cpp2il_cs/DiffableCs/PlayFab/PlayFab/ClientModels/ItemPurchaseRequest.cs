namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ItemPurchaseRequest : PlayFabBaseModel
{
	public string Annotation; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18
	public uint Quantity; //Field offset: 0x20
	public List<String> UpgradeFromItems; //Field offset: 0x28

	public ItemPurchaseRequest() { }

}

