using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKPurchaseOptions
{
	[JsonProperty("store")]
	public SKPurchaseStore? Store { get; set; }

	public bool IsOfferPersonalized { get; set; }

	[JsonConstructor]
	public SKPurchaseOptions()
	{
	}
}
