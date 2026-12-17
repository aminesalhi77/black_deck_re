using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKPurchasedProductsInfo
{
	[JsonProperty("inApps")]
	public string[] ProductIds { get; set; }

	[JsonProperty("activeSubscriptions")]
	public SKInAppSubscription[] ActiveSubscriptions { get; set; }

	[JsonProperty("expiredSubscriptions")]
	public string[] ExpiredSubscriptions { get; set; }

	[JsonProperty("error")]
	public SKBillingError Error { get; set; }

	[JsonConstructor]
	public SKPurchasedProductsInfo()
	{
	}
}
