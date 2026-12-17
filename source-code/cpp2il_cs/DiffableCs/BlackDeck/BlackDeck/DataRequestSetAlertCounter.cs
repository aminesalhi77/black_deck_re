namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class DataRequestSetAlertCounter : BaseRequest<DataRequestSetAlertCounter, DataResultSetAlertCounter>
{
	public AlertType AlertType; //Field offset: 0x48
	public int Counter; //Field offset: 0x4C

	public DataRequestSetAlertCounter(AlertType alertType, int counter) { }

}

