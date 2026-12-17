using System.Collections.Generic;

namespace BlackDeck.Data;

internal class PurchaseDungeonOpenRequestHandler : DataPurchaseRequestHandler
{
	protected override IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
	{
		return null;
	}

	protected override List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time1)
	{
		return null;
	}
}
