namespace BlackDeck;

public interface IDataModelIAP
{
	IDataPurchase GetLastPurchase(string productId);
}
