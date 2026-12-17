namespace BlackDeck;

public class DataRequestNotificationsUpdateSettings : BaseRequest<DataRequestNotificationsUpdateSettings, DataResultNotificationsUpdateSettings>
{
	public bool DisabledSentKey;

	public int TimezoneSentKey;

	public DataRequestNotificationsUpdateSettings(bool disabledSentKey, int timezoneSentKey)
	{
	}
}
