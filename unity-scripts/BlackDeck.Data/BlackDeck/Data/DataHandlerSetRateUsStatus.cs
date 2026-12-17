namespace BlackDeck.Data;

internal class DataHandlerSetRateUsStatus : DataHandlerBase<DataRequestSetRateUsStatus, DataResultSetRateUsStatus>
{
	protected override bool HandleRequest(DataRequestSetRateUsStatus request, IDataRequestContext context)
	{
		return false;
	}
}
