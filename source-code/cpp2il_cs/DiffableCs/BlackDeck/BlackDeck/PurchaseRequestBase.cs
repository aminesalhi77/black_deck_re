namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public abstract class PurchaseRequestBase : BaseRewardClaimRequest<PurchaseRequestBase, PurchaseRequestResult>
{
	public string ItemId; //Field offset: 0x58

	public virtual string OperationId
	{
		 get { } //Length: 108
	}

	[JsonConstructor]
	protected PurchaseRequestBase() { }

	protected PurchaseRequestBase(string source, string itemId) { }

	public virtual string get_OperationId() { }

}

