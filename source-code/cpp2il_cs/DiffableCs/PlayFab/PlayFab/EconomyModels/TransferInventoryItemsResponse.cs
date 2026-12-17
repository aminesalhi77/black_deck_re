namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class TransferInventoryItemsResponse : PlayFabResultCommon
{
	public List<String> GivingTransactionIds; //Field offset: 0x20
	public string IdempotencyId; //Field offset: 0x28
	public List<String> ReceivingTransactionIds; //Field offset: 0x30

	public TransferInventoryItemsResponse() { }

}

