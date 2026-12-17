using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKProduct
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("type")]
	public SKProductType Type { get; set; }

	[JsonProperty("description")]
	public string Description { get; set; }

	[JsonProperty("price")]
	public float Price { get; set; }

	[JsonProperty("currencyCode")]
	public string CurrencyCode { get; set; }

	[JsonProperty("isSayPayAvailable")]
	public bool IsSayPayAvailable { get; set; }

	[JsonProperty("localizedPrice")]
	public string LocalizedPrice { get; set; }

	[CanBeNull]
	[JsonProperty("subscriptionPeriod")]
	public string SubscriptionPeriod { get; set; }

	[CanBeNull]
	[JsonProperty("subscriptionDiscounts")]
	public SKProductDiscount[] SubscriptionDiscounts { get; set; }

	[JsonConstructor]
	public SKProduct()
	{
	}
}
