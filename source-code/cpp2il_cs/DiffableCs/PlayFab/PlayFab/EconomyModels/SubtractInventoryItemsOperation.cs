namespace PlayFab.EconomyModels;

public class SubtractInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x14
	[Nullable(1)]
	public InventoryItemReference Item; //Field offset: 0x18

	public SubtractInventoryItemsOperation() { }

}

