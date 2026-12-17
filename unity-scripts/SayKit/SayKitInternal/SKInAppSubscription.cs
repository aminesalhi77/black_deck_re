using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace SayKitInternal;

[Preserve]
public class SKInAppSubscription
{
	[JsonProperty("productId")]
	public string ProductId { get; set; }

	[JsonProperty("transactionId")]
	public string TransactionId { get; set; }

	[JsonProperty("isActive")]
	public bool IsActive { get; set; }

	[CanBeNull]
	[JsonProperty("autoRenewProductId")]
	public string AutoRenewProductId { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("startDate")]
	public long StartDate { get; set; }

	[JsonProperty("expirationDate")]
	public long ExpirationDate { get; set; }

	[JsonProperty("isTrial")]
	public bool IsTrial { get; set; }

	[CanBeNull]
	[JsonProperty("gracePeriodEndDate")]
	public string GracePeriodEndDate { get; set; }

	[JsonProperty("cancelReason")]
	public string CancelReason { get; set; }

	[JsonProperty("wasIntro")]
	public bool WasIntro { get; set; }

	[JsonProperty("wasTrial")]
	public bool WasTrial { get; set; }

	[CanBeNull]
	[JsonProperty("subscriptionGroupIdentifier")]
	public string SubscriptionGroupIdentifier { get; set; }

	[JsonConstructor]
	public SKInAppSubscription()
	{
	}
}
