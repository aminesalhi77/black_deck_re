using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKProductDiscount
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("price")]
	public string Price { get; set; }

	[JsonProperty("localizedPrice")]
	public string LocalizedPrice { get; set; }

	[JsonProperty("paymentMode")]
	public string PaymentMode { get; set; }

	[JsonProperty("currencyCode")]
	public string CurrencyCode { get; set; }

	[JsonProperty("period")]
	public string Period { get; set; }

	[JsonConstructor]
	public SKProductDiscount()
	{
	}
}
