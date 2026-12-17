namespace BlackDeck;

public class DataRequestSetLastOpenPopupTime : BaseRequest<DataRequestSetLastOpenPopupTime, DataResultSetLastOpenPopupTime>
{
	public string LastOpenPopupTime;

	public DataRequestSetLastOpenPopupTime(string lastOpenPopupTime)
	{
	}
}
