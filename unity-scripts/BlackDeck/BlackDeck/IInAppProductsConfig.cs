using System.Collections.Generic;

namespace BlackDeck;

public interface IInAppProductsConfig : IConfigServer
{
	IReadOnlyList<IInAppPrices> InAppPricesList { get; }

	IEnumerable<string> SubscriptionProductsId { get; }

	bool IsSubscriptionProduct(string productId);
}
