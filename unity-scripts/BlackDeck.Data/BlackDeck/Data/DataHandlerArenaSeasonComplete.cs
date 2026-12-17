namespace BlackDeck.Data;

internal sealed class DataHandlerArenaSeasonComplete : DataHandlerBase<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
{
	protected override bool HandleRequest(DataRequestArenaSeasonComplete request, IDataRequestContext context)
	{
		return false;
	}
}
