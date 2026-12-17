using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidateSubscriptionGoogleRequest
{
	[DataMember(Name = "persist")]
	[Preserve]
	public bool Persist { get; set; }

	[DataMember(Name = "receipt")]
	[Preserve]
	public string Receipt { get; set; }
}
