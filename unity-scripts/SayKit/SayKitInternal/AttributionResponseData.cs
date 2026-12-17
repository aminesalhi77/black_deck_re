using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class AttributionResponseData
{
	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("creative")]
	public string Creative { get; set; }

	[JsonProperty("campaign")]
	public string Campaign { get; set; }

	public AttributionResponseData(string status, string creative, string campaign)
	{
	}
}
