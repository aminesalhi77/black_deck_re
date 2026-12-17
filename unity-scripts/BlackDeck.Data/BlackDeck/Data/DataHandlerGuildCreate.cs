namespace BlackDeck.Data;

internal sealed class DataHandlerGuildCreate : DataHandlerBase<DataRequestGuildCreate, DataResultGuildCreate>
{
	protected override bool HandleRequest(DataRequestGuildCreate request, IDataRequestContext context)
	{
		return false;
	}
}
