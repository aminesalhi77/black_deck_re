namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string IdempotencyId; //Field offset: 0x30
	public InventoryItem Item; //Field offset: 0x38

	public UpdateInventoryItemsRequest() { }

}

