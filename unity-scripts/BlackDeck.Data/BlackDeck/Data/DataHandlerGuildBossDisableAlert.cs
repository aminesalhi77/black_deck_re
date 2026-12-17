namespace BlackDeck.Data;

internal class DataHandlerGuildBossDisableAlert : DataHandlerBase<DataRequestGuildBossDisableAlert, DataResultGuildBossDisableAlert>
{
	protected override bool HandleRequest(DataRequestGuildBossDisableAlert request, IDataRequestContext context)
	{
		return false;
	}
}
