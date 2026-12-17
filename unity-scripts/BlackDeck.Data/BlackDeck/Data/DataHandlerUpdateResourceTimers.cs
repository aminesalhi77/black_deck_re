namespace BlackDeck.Data;

internal class DataHandlerUpdateResourceTimers : DataHandlerBase<DataRequestUpdateResourceTimer, DataResultUpdateResourceTimer>
{
	protected override bool HandleRequest(DataRequestUpdateResourceTimer request, IDataRequestContext context)
	{
		return false;
	}
}
