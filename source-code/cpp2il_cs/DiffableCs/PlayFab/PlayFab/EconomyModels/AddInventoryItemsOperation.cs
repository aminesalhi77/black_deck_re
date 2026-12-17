namespace PlayFab.EconomyModels;

public class AddInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	[Nullable(1)]
	public InventoryItemReference Item; //Field offset: 0x18

	public AddInventoryItemsOperation() { }

}

