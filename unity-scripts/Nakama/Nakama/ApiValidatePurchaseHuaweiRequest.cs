using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatePurchaseHuaweiRequest
{
	[Preserve]
	[DataMember(Name = "persist")]
	public bool Persist { get; set; }

	[DataMember(Name = "purchase")]
	[Preserve]
	public string Purchase { get; set; }

	[DataMember(Name = "signature")]
	[Preserve]
	public string Signature { get; set; }
}
