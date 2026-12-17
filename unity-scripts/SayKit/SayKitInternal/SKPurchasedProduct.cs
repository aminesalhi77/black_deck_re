using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKPurchasedProduct
{
	[JsonProperty("productId")]
	public string Id { get; set; }

	[JsonProperty("currencyCode")]
	public string CurrencyCode { get; set; }

	[JsonProperty("localizedPrice")]
	public string LocalizedPrice { get; set; }

	[JsonProperty("payload")]
	public string Payload { get; set; }

	[JsonProperty("store")]
	public SKPurchaseStore Store { get; set; }

	[JsonProperty("transactionId")]
	public string TransactionId { get; set; }

	[JsonProperty("productType")]
	public SKProductType? Type { get; set; }

	[JsonConstructor]
	public SKPurchasedProduct()
	{
	}
}
