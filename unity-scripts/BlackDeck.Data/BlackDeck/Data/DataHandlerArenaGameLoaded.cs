namespace BlackDeck.Data;

internal sealed class DataHandlerArenaGameLoaded : DataHandlerBase<DataRequestArenaGameLoaded, DataResultArenaGameLoaded>
{
	protected override bool HandleRequest(DataRequestArenaGameLoaded request, IDataRequestContext context)
	{
		return false;
	}

	private void ResetLeagueAfterMonth(IDataRequestContext context)
	{
	}
}
