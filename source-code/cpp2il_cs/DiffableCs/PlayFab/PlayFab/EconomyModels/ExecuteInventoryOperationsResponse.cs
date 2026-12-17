namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class ExecuteInventoryOperationsResponse : PlayFabResultCommon
{
	public string IdempotencyId; //Field offset: 0x20
	public List<String> TransactionIds; //Field offset: 0x28

	public ExecuteInventoryOperationsResponse() { }

}

