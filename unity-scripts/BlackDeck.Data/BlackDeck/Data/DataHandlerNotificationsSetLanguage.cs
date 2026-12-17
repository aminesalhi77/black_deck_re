namespace BlackDeck.Data;

internal class DataHandlerNotificationsSetLanguage : DataHandlerBase<DataRequestNotificationsSetLanguage, DataResultNotificationsSetLanguage>
{
	protected override bool HandleRequest(DataRequestNotificationsSetLanguage requestNotifications, IDataRequestContext context)
	{
		return false;
	}
}
