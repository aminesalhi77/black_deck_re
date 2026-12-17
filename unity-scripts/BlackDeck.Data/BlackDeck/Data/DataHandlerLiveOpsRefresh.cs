using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataHandlerLiveOpsRefresh : DataHandlerBase<DataRequestLiveOpsRefresh, DataResultLiveOpsRefresh>
{
	protected override bool HandleRequest(DataRequestLiveOpsRefresh request, IDataRequestContext context)
	{
		return false;
	}

	private static bool AllRelatedEventsEnded(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context)
	{
		return false;
	}

	private bool StartEvent(IConfig config, IConfigLiveOpsEvent liveOpsConfig, DataModelLiveOps liveOps)
	{
		return false;
	}

	private bool ResetEventMissions(DataPlayer playerData, IConfigLiveOpsEvent liveOpsConfig)
	{
		return false;
	}

	private bool TryTriggerNewbieEvent(IDataContext context, IConfigLiveOpsEvent config, DataModelLiveOps model, Dictionary<string, DataModelLiveOps> liveops)
	{
		return false;
	}

	public static void SetStatus(DataModelLiveOps liveOps, LiveOpsStatus newStatus, ref bool isChanged)
	{
	}

	private void UpdateShopPacks(IDataRequestContext context, IConfigShop configShop)
	{
	}
}
