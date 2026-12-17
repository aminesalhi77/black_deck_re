namespace BlackDeck.Data;

internal sealed class DataHandlerArenaLeaderboardInfo : DataHandlerBase<DataRequestArenaLeaderboardInfo, DataResultArenaLeaderboardInfo>
{
	protected override bool HandleRequest(DataRequestArenaLeaderboardInfo request, IDataRequestContext context)
	{
		return false;
	}
}
