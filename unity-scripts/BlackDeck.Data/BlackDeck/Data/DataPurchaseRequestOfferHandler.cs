using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataPurchaseRequestOfferHandler : DataPurchaseRequestHandler
{
	protected override IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
	{
		return null;
	}

	protected override List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time)
	{
		return null;
	}

	private List<IDataEventBase> ApplyItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time, IGameRandom random)
	{
		return null;
	}

	protected override IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context)
	{
		return null;
	}
}
