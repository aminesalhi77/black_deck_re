namespace BlackDeck.Data;

public sealed class PurchaseShopRewardRequestResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Reward; //Field offset: 0x18

	public PurchaseShopRewardRequestResult() { }

}

