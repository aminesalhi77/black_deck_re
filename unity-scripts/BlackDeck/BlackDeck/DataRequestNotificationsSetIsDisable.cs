namespace BlackDeck;

public class DataRequestNotificationsSetIsDisable : BaseRequest<DataRequestNotificationsSetIsDisable, DataResultNotificationsSetIsDisable>
{
	public bool NewState;

	public DataRequestNotificationsSetIsDisable(bool newState)
	{
	}
}
