namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelIAP
{

	public IDataPurchase GetLastPurchase(string productId) { }

}

