namespace PlayFab.EconomyModels;

public class DeleteInventoryItemsOperation : PlayFabBaseModel
{
	[Nullable(1)]
	public InventoryItemReference Item; //Field offset: 0x10

	public DeleteInventoryItemsOperation() { }

}

