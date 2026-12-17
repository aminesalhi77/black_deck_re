namespace PlayFab.ClientModels;

public class PurchaseItemResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ItemInstance> Items; //Field offset: 0x20

	public PurchaseItemResult() { }

}

