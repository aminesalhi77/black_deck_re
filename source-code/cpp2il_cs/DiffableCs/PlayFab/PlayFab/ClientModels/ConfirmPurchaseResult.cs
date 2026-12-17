namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ConfirmPurchaseResult : PlayFabResultCommon
{
	public List<ItemInstance> Items; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public DateTime PurchaseDate; //Field offset: 0x30

	public ConfirmPurchaseResult() { }

}

