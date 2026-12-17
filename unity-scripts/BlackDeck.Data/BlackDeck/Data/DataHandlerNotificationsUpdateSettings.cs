namespace BlackDeck.Data;

internal class DataHandlerNotificationsUpdateSettings : DataHandlerBase<DataRequestNotificationsUpdateSettings, DataResultNotificationsUpdateSettings>
{
	protected override bool HandleRequest(DataRequestNotificationsUpdateSettings requestNotifications, IDataRequestContext context)
	{
		return false;
	}
}
