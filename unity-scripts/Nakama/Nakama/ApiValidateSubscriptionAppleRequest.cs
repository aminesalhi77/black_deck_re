using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidateSubscriptionAppleRequest
{
	[Preserve]
	[DataMember(Name = "persist")]
	public bool Persist { get; set; }

	[Preserve]
	[DataMember(Name = "receipt")]
	public string Receipt { get; set; }
}
