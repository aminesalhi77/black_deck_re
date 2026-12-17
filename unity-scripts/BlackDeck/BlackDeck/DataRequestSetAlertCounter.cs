namespace BlackDeck;

public class DataRequestSetAlertCounter : BaseRequest<DataRequestSetAlertCounter, DataResultSetAlertCounter>
{
	public AlertType AlertType;

	public int Counter;

	public DataRequestSetAlertCounter(AlertType alertType, int counter)
	{
	}
}
