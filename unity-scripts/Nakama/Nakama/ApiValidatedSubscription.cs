using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatedSubscription : IApiValidatedSubscription
{
	[DataMember(Name = "active")]
	[Preserve]
	public bool Active { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[IgnoreDataMember]
	public ApiStoreEnvironment Environment => ApiStoreEnvironment.UNKNOWN;

	[DataMember(Name = "environment")]
	[Preserve]
	public ApiStoreEnvironment _environment { get; set; }

	[DataMember(Name = "expiry_time")]
	[Preserve]
	public string ExpiryTime { get; set; }

	[DataMember(Name = "original_transaction_id")]
	[Preserve]
	public string OriginalTransactionId { get; set; }

	[DataMember(Name = "product_id")]
	[Preserve]
	public string ProductId { get; set; }

	[Preserve]
	[DataMember(Name = "provider_notification")]
	public string ProviderNotification { get; set; }

	[DataMember(Name = "provider_response")]
	[Preserve]
	public string ProviderResponse { get; set; }

	[Preserve]
	[DataMember(Name = "purchase_time")]
	public string PurchaseTime { get; set; }

	[Preserve]
	[DataMember(Name = "refund_time")]
	public string RefundTime { get; set; }

	[IgnoreDataMember]
	public ApiStoreProvider Store => ApiStoreProvider.APPLE_APP_STORE;

	[Preserve]
	[DataMember(Name = "store")]
	public ApiStoreProvider _store { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[DataMember(Name = "user_id")]
	[Preserve]
	public string UserId { get; set; }
}
