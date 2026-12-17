namespace BlackDeck.Data;

internal class DataHandlerSetTimer : DataHandlerBase<DataRequestSetTimer, DataResultSetTimer>
{
	protected override bool HandleRequest(DataRequestSetTimer request, IDataRequestContext context)
	{
		return false;
	}
}
