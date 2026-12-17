namespace BlackDeck;

public class DataRequestIAPClearPurchase : BaseRequest<DataRequestIAPClearPurchase, DataResultIAPClearPurchase>
{
	public string ProductId;

	public DataRequestIAPClearPurchase(string productId)
	{
	}
}
