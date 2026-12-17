namespace BlackDeck.Data;

internal class DataHandlerNotificationsSetPushToken : DataHandlerBase<DataRequestNotificationsSetPushToken, DataResultNotificationsSetPushToken>
{
	protected override bool HandleRequest(DataRequestNotificationsSetPushToken requestNotifications, IDataRequestContext context)
	{
		return false;
	}
}
