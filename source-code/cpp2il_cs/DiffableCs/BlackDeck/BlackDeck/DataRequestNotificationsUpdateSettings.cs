namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestNotificationsUpdateSettings : BaseRequest<DataRequestNotificationsUpdateSettings, DataResultNotificationsUpdateSettings>
{
	public bool DisabledSentKey; //Field offset: 0x48
	public int TimezoneSentKey; //Field offset: 0x4C

	public DataRequestNotificationsUpdateSettings(bool disabledSentKey, int timezoneSentKey) { }

}

