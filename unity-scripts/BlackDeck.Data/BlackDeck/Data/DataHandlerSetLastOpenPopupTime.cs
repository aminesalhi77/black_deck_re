namespace BlackDeck.Data;

internal class DataHandlerSetLastOpenPopupTime : DataHandlerBase<DataRequestSetLastOpenPopupTime, DataResultSetLastOpenPopupTime>
{
	protected override bool HandleRequest(DataRequestSetLastOpenPopupTime request, IDataRequestContext context)
	{
		return false;
	}
}
