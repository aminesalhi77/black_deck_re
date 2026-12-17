namespace BlackDeck.Data;

internal sealed class DataHandlerGuildJoin : DataHandlerBase<DataRequestGuildJoin, DataResultGuildJoin>
{
	protected override bool HandleRequest(DataRequestGuildJoin request, IDataRequestContext context)
	{
		return false;
	}
}
