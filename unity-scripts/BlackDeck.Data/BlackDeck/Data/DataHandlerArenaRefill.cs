namespace BlackDeck.Data;

internal sealed class DataHandlerArenaRefill : DataHandlerBase<DataRequestArenaRefill, DataResultArenaRefill>
{
	protected override bool HandleRequest(DataRequestArenaRefill request, IDataRequestContext context)
	{
		return false;
	}
}
