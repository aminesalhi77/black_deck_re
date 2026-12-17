namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarDisableNewWarAlert : DataHandlerBase<DataRequestGuildWarDisableNewWarAlert, DataResultGuildWarDisableNewWarAlert>
{
	protected override bool HandleRequest(DataRequestGuildWarDisableNewWarAlert request, IDataRequestContext context)
	{
		return false;
	}
}
