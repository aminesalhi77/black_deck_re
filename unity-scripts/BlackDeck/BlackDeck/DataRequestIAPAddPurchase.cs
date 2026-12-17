using System.Collections.Generic;

namespace BlackDeck;

public class DataRequestIAPAddPurchase : BaseRequest<DataRequestIAPAddPurchase, DataResultIAPAddPurchase>
{
	public long Time;

	public string ProductId;

	public string? OfferId;

	public IReadOnlyList<IDataModelItem> Loot;

	public string? PlacementId;

	public DataRequestIAPAddPurchase(long time, string productId, string? offerId, IReadOnlyList<IDataModelItem> loot, string? placementId)
	{
	}
}
