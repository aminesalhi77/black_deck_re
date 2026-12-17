using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatePurchaseGoogleRequest
{
	[DataMember(Name = "persist")]
	[Preserve]
	public bool Persist { get; set; }

	[Preserve]
	[DataMember(Name = "purchase")]
	public string Purchase { get; set; }
}
