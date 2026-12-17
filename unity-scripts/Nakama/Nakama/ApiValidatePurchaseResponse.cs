using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatePurchaseResponse
{
	[DataMember(Name = "validated_purchases")]
	[Preserve]
	public List<ApiValidatedPurchase> _validatedPurchases { get; set; }
}
