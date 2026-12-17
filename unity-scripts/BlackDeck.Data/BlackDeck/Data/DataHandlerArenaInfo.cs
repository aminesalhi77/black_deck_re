namespace BlackDeck.Data;

internal sealed class DataHandlerArenaInfo : DataHandlerBase<DataRequestArenaInfo, DataResultArenaInfo>
{
	protected override bool HandleRequest(DataRequestArenaInfo request, IDataRequestContext context)
	{
		return false;
	}

	private void UpdateGuildsInfo(DataRequestArenaInfo request, DataRootModelArena playerArena)
	{
	}
}
