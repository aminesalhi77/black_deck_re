using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidateSubscriptionResponse
{
	[Preserve]
	[DataMember(Name = "validated_subscription")]
	public ApiValidatedSubscription _validatedSubscription { get; set; }
}
