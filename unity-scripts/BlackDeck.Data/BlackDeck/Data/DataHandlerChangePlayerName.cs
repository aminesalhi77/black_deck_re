namespace BlackDeck.Data;

internal class DataHandlerChangePlayerName : DataHandlerBase<DataRequestChangePlayerName, DataResultChangePlayerName>
{
	protected override bool HandleRequest(DataRequestChangePlayerName request, IDataRequestContext context)
	{
		return false;
	}
}
