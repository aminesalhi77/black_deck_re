namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetInventoryItemsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<InventoryItem> Items; //Field offset: 0x28

	public GetInventoryItemsResponse() { }

}

