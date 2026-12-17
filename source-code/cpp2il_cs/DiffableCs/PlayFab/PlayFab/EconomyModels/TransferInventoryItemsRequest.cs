namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class TransferInventoryItemsRequest : PlayFabRequestCommon
{
	public int Amount; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public bool DeleteEmptyStacks; //Field offset: 0x28
	public string GivingCollectionId; //Field offset: 0x30
	public EntityKey GivingEntity; //Field offset: 0x38
	public InventoryItemReference GivingItem; //Field offset: 0x40
	public string IdempotencyId; //Field offset: 0x48
	public string ReceivingCollectionId; //Field offset: 0x50
	public EntityKey ReceivingEntity; //Field offset: 0x58
	public InventoryItemReference ReceivingItem; //Field offset: 0x60

	public TransferInventoryItemsRequest() { }

}

