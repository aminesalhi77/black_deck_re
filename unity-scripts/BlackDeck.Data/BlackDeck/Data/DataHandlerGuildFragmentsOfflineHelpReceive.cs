using System.Collections.Generic;

namespace BlackDeck.Data;

internal sealed class DataHandlerGuildFragmentsOfflineHelpReceive : DataHandlerBase<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
	{
		return false;
	}

	private bool HandleActiveRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
	{
		return false;
	}

	private bool HandleExpiredRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context)
	{
		return false;
	}

	private void ApplyLoot(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context, List<DataModelItem> loot, IConfigCard cardConfig)
	{
	}
}
