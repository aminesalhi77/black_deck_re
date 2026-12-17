namespace BlackDeck.Data;

internal class DataHandlerMissionUpdate : DataHandlerBase<DataRequestMissionUpdate, DataResultMissionUpdate>
{
	protected override bool HandleRequest(DataRequestMissionUpdate request, IDataRequestContext context)
	{
		return false;
	}
}
