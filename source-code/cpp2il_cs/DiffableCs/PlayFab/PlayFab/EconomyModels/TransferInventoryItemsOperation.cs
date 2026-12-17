namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class TransferInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x14
	public InventoryItemReference GivingItem; //Field offset: 0x18
	public InventoryItemReference ReceivingItem; //Field offset: 0x20

	public TransferInventoryItemsOperation() { }

}

