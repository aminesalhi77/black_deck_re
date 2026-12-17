using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatePurchaseFacebookInstantRequest
{
	[Preserve]
	[DataMember(Name = "persist")]
	public bool Persist { get; set; }

	[DataMember(Name = "signed_request")]
	[Preserve]
	public string SignedRequest { get; set; }
}
