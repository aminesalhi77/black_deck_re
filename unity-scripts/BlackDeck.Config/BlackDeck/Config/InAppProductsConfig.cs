using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

namespace BlackDeck.Config;

[Serializable]
[Preserve]
public class InAppProductsConfig : IInAppProductsConfig, IConfigServer
{
	[JsonProperty]
	private InAppPrices[] inAppPricesList;

	[JsonProperty]
	private string[] inSubscribePricesList;

	[JsonIgnore]
	private HashSet<string>? _subscriptionHashSet;

	[JsonIgnore]
	public IReadOnlyList<IInAppPrices> InAppPricesList => null;

	[JsonIgnore]
	public IEnumerable<string> SubscriptionProductsId => null;

	public bool IsSubscriptionProduct(string productId)
	{
		return false;
	}

	[JsonConstructor]
	public InAppProductsConfig()
	{
	}

	public InAppProductsConfig(IEnumerable<InAppPrices> inAppPrices, IEnumerable<string> inSubscribePrices)
	{
	}

	public JToken GetServerJson()
	{
		return null;
	}
}
