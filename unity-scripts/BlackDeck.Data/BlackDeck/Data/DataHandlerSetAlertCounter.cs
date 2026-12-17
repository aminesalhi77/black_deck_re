namespace BlackDeck.Data;

internal class DataHandlerSetAlertCounter : DataHandlerBase<DataRequestSetAlertCounter, DataResultSetAlertCounter>
{
	protected override bool HandleRequest(DataRequestSetAlertCounter request, IDataRequestContext context)
	{
		return false;
	}
}
