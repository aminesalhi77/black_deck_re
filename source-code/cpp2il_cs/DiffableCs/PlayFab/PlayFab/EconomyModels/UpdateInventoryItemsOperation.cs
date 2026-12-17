namespace PlayFab.EconomyModels;

public class UpdateInventoryItemsOperation : PlayFabBaseModel
{
	[Nullable(1)]
	public InventoryItem Item; //Field offset: 0x10

	public UpdateInventoryItemsOperation() { }

}

