namespace BlackDeck;

[NullableContext(1)]
public interface IInAppProductsConfig : IConfigServer
{

	public IReadOnlyList<IInAppPrices> InAppPricesList
	{
		 get { } //Length: 0
	}

	public IEnumerable<String> SubscriptionProductsId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IInAppPrices> get_InAppPricesList() { }

	public IEnumerable<String> get_SubscriptionProductsId() { }

	public bool IsSubscriptionProduct(string productId) { }

}

