namespace BlackDeck;

public class DataRequestSetRateUsStatus : BaseRequest<DataRequestSetRateUsStatus, DataResultSetRateUsStatus>
{
	public int NewStatus;

	public DataRequestSetRateUsStatus(int newStatus)
	{
	}
}
