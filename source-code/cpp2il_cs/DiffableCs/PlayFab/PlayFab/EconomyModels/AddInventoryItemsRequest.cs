namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class AddInventoryItemsRequest : PlayFabRequestCommon
{
	public int Amount; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string IdempotencyId; //Field offset: 0x38
	public InventoryItemReference Item; //Field offset: 0x40

	public AddInventoryItemsRequest() { }

}

