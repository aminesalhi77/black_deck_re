namespace BlackDeck.Data;

public class PurchaseShopRewardRequest : BaseRewardClaimRequest<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
{
	public bool IsAdReward;

	public int Amount;

	public string PackId;

	public NetworkInventoryItem? NetworkInventoryItem { get; }

	public PurchaseShopRewardRequest(SourceData source, NetworkInventoryItem? networkInventoryItem = null)
	{
	}
}
