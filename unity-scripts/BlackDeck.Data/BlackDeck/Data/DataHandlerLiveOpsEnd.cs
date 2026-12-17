using System.Collections.Generic;

namespace BlackDeck.Data;

internal sealed class DataHandlerLiveOpsEnd : DataHandlerBase<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
{
	protected override bool HandleRequest(DataRequestLiveOpsEnd request, IDataRequestContext context)
	{
		return false;
	}

	private List<DataModelItem> ExchangeExpiredRewards(IDataRequestContext context, IGameTime time, List<DataModelItem> rewards)
	{
		return null;
	}

	private bool ExchangeSoftCurrency(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataRequestLiveOpsEnd request, out List<DataModelItem> loot)
	{
		loot = null;
		return false;
	}

	private List<DataModelItem> AddMissionsLoot(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataPlayer playerData, IGameRandom random)
	{
		return null;
	}
}
