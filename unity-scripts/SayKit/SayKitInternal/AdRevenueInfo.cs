using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

public class AdRevenueInfo
{
	[JsonProperty("ID")]
	public string ID;

	[JsonProperty("SubID")]
	public string SubID;

	[JsonConverter(typeof(SayKitDoubleConverter))]
	[JsonProperty("Amount")]
	public double Amount;

	[Preserve]
	[JsonConstructor]
	public AdRevenueInfo()
	{
	}
}
