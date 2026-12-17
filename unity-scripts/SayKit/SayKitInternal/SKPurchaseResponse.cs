using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKPurchaseResponse
{
	[JsonProperty("success")]
	public bool Success { get; set; }

	[JsonProperty("details")]
	public SKPurchasedProduct PurchasedProduct { get; set; }

	[JsonProperty("error")]
	public SKBillingError Error { get; set; }

	[JsonConstructor]
	public SKPurchaseResponse()
	{
	}
}
