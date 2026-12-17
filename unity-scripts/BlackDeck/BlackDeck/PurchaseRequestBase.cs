using Newtonsoft.Json;

namespace BlackDeck;

public abstract class PurchaseRequestBase : BaseRewardClaimRequest<PurchaseRequestBase, PurchaseRequestResult>
{
	public string ItemId;

	public override string OperationId => null;

	[JsonConstructor]
	protected PurchaseRequestBase()
	{
	}

	protected PurchaseRequestBase(string source, string itemId)
	{
	}
}
