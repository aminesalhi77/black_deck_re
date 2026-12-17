namespace BlackDeck.Data;

internal sealed class DataHandlerArenaUpdatePlayer : DataHandlerBase<DataRequestArenaUpdatePlayer, DataResultArenaUpdatePlayer>
{
	protected override bool HandleRequest(DataRequestArenaUpdatePlayer request, IDataRequestContext context)
	{
		return false;
	}
}
