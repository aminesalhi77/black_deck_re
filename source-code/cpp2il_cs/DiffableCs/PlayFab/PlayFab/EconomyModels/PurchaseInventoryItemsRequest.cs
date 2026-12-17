namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseInventoryItemsRequest : PlayFabRequestCommon
{
	public int Amount; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public bool DeleteEmptyStacks; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x38
	public string IdempotencyId; //Field offset: 0x40
	public InventoryItemReference Item; //Field offset: 0x48
	public List<PurchasePriceAmount> PriceAmounts; //Field offset: 0x50
	public string StoreId; //Field offset: 0x58

	public PurchaseInventoryItemsRequest() { }

}

