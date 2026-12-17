namespace BlackDeck.Data;

internal class DataHandlerCompleteStartMiniGame : DataHandlerBase<DataRequestCompleteStartMiniGame, DataResultCompleteStartMiniGame>
{
	protected override bool HandleRequest(DataRequestCompleteStartMiniGame request, IDataRequestContext context)
	{
		return false;
	}
}
