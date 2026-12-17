namespace BlackDeck.Data;

internal sealed class DataHandlerArenaCheckDefense : DataHandlerBase<DataRequestArenaCheckDefense, DataResultArenaCheckDefense>
{
	protected override bool HandleRequest(DataRequestArenaCheckDefense request, IDataRequestContext context)
	{
		return false;
	}
}
