namespace Facebook.Unity;

public class SubscribableProduct
{
	public string Title { get; private set; }

	public string ProductID { get; private set; }

	public string Description { get; private set; }

	public string ImageURI { get; private set; }

	public string Price { get; private set; }

	public double? PriceAmount { get; private set; }

	public string PriceCurrencyCode { get; private set; }

	public string SubscriptionTerm { get; private set; }

	internal SubscribableProduct(string title, string productID, string description, string imageURI, string price, double? priceAmount, string priceCurrencyCode, string subscriptionTerm)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
