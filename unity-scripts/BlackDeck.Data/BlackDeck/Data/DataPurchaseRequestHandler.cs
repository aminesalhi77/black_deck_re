using System.Collections.Generic;

namespace BlackDeck.Data;

internal abstract class DataPurchaseRequestHandler : DataHandlerBase<PurchaseRequestBase, PurchaseRequestResult>
{
	protected override bool HandleRequest(PurchaseRequestBase request, IDataRequestContext context)
	{
		return false;
	}

	protected virtual IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context)
	{
		return null;
	}

	protected virtual IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context)
	{
		return null;
	}

	protected virtual List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time)
	{
		return null;
	}

	protected virtual List<IDataEventBase> ApplyBoughtItemsWithLimits(PurchaseRequestBase inRequest, IDataRequestContext context, IGameRandom random)
	{
		return null;
	}
}
