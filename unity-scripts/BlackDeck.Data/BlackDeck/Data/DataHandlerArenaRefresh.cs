namespace BlackDeck.Data;

internal sealed class DataHandlerArenaRefresh : DataHandlerBase<DataRequestArenaRefresh, DataResultArenaRefresh>
{
	protected override bool HandleRequest(DataRequestArenaRefresh request, IDataRequestContext context)
	{
		return false;
	}

	private void UpdateLeaders(DataRequestArenaRefresh request, DataPlayer player, DataRootModelArena playerArena)
	{
	}

	private void UpdateGuildsShortInfo(DataRequestArenaRefresh request, DataRootModelArena playerArena)
	{
	}

	private void UpdatePosition(DataRequestArenaRefresh request, DataRootModelArena playerArena)
	{
	}
}
