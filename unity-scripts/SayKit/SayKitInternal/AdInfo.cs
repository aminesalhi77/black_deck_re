using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

public class AdInfo
{
	[JsonProperty("adunit")]
	public string MaxAdUnit;

	[JsonProperty("network_name")]
	public string NetworkName;

	[JsonProperty("creative_id")]
	public string MaxCreativeId;

	[JsonProperty("cpm")]
	[JsonConverter(typeof(SayKitDoubleConverter))]
	public double Cpm;

	[Preserve]
	[JsonConstructor]
	public AdInfo()
	{
	}
}
