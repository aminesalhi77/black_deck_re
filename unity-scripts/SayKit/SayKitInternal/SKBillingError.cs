using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKBillingError
{
	[JsonProperty("message")]
	public string Message { get; set; }

	[JsonProperty("type")]
	[JsonConverter(typeof(SKBillingErrorTypeJsonConverter))]
	public SKBillingErrorType Type { get; set; }

	[JsonConstructor]
	public SKBillingError()
	{
	}

	public SKBillingError(string message)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
