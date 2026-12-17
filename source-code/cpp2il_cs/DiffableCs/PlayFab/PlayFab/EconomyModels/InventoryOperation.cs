namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class InventoryOperation : PlayFabBaseModel
{
	public AddInventoryItemsOperation Add; //Field offset: 0x10
	public DeleteInventoryItemsOperation Delete; //Field offset: 0x18
	public PurchaseInventoryItemsOperation Purchase; //Field offset: 0x20
	public SubtractInventoryItemsOperation Subtract; //Field offset: 0x28
	public TransferInventoryItemsOperation Transfer; //Field offset: 0x30
	public UpdateInventoryItemsOperation Update; //Field offset: 0x38

	public InventoryOperation() { }

}

