using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKFetchProduct
{
	[JsonProperty("products")]
	public SKProduct[] Products { get; set; }

	[JsonProperty("error")]
	public SKBillingError Error { get; set; }

	[JsonConstructor]
	public SKFetchProduct()
	{
	}
}
