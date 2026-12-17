namespace BlackDeck.Data;

internal sealed class DataHandlerGuildLeave : DataHandlerBase<DataRequestGuildLeave, DataResultGuildLeave>
{
	protected override bool HandleRequest(DataRequestGuildLeave request, IDataRequestContext context)
	{
		return false;
	}
}
