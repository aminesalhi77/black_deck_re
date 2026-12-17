namespace BlackDeck.Data;

internal sealed class DataHandlerArenaLeagueChanged : DataHandlerBase<DataRequestArenaLeagueChanged, DataResultArenaLeagueChanged>
{
	protected override bool HandleRequest(DataRequestArenaLeagueChanged request, IDataRequestContext context)
	{
		return false;
	}
}
