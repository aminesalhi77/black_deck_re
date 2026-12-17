namespace BlackDeck;

public class DataRequestNotificationsSetPushToken : BaseRequest<DataRequestNotificationsSetPushToken, DataResultNotificationsSetPushToken>
{
	public string PushToken;

	public DataRequestNotificationsSetPushToken(string pushToken)
	{
	}
}
