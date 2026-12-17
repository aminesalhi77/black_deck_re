namespace BlackDeck;

public class DataRequestNotificationsSetLanguage : BaseRequest<DataRequestNotificationsSetLanguage, DataResultNotificationsSetLanguage>
{
	public string Language;

	public DataRequestNotificationsSetLanguage(string language)
	{
	}
}
