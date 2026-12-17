using System.Runtime.Serialization;

namespace Nakama;

internal class ApiValidatedPurchase
{
	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[Preserve]
	[DataMember(Name = "environment")]
	public ApiStoreEnvironment _environment { get; set; }

	[DataMember(Name = "product_id")]
	[Preserve]
	public string ProductId { get; set; }

	[Preserve]
	[DataMember(Name = "provider_response")]
	public string ProviderResponse { get; set; }

	[Preserve]
	[DataMember(Name = "purchase_time")]
	public string PurchaseTime { get; set; }

	[DataMember(Name = "refund_time")]
	[Preserve]
	public string RefundTime { get; set; }

	[DataMember(Name = "seen_before")]
	[Preserve]
	public bool SeenBefore { get; set; }

	[Preserve]
	[DataMember(Name = "store")]
	public ApiStoreProvider _store { get; set; }

	[DataMember(Name = "transaction_id")]
	[Preserve]
	public string TransactionId { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[DataMember(Name = "user_id")]
	[Preserve]
	public string UserId { get; set; }
}
