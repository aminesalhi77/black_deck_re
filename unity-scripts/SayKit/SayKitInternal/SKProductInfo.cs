using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKProductInfo
{
	[JsonProperty("product_type")]
	public SKProductType Type { get; set; }

	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonConstructor]
	public SKProductInfo()
	{
	}
}
