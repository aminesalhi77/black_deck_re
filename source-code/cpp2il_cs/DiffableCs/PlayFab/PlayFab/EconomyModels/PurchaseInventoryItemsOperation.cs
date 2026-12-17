namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x14
	public InventoryItemReference Item; //Field offset: 0x18
	public List<PurchasePriceAmount> PriceAmounts; //Field offset: 0x20
	public string StoreId; //Field offset: 0x28

	public PurchaseInventoryItemsOperation() { }

}

