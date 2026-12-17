namespace BlackDeck.Data;

internal class DataHandlerNotificationsSetIsDisable : DataHandlerBase<DataRequestNotificationsSetIsDisable, DataResultNotificationsSetIsDisable>
{
	protected override bool HandleRequest(DataRequestNotificationsSetIsDisable requestNotifications, IDataRequestContext context)
	{
		return false;
	}
}
