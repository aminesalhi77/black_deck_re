namespace BlackDeck.Feature.BillingService;

[Extension]
public static class SaKitExtensions
{

	[Extension]
	[NullableContext(1)]
	public static IapTransaction GetIapTransaction(SKPurchasedProduct purchasedProduct) { }

}

