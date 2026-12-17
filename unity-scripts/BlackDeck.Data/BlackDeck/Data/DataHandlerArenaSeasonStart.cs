namespace BlackDeck.Data;

internal class DataHandlerArenaSeasonStart : DataHandlerBase<DataRequestArenaSeasonStart, DataResultArenaSeasonStart>
{
	protected override bool HandleRequest(DataRequestArenaSeasonStart request, IDataRequestContext context)
	{
		return false;
	}
}
