using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersPurchaseValidate : NetworkParametersBase
{
	[JsonProperty("TestPurchase")]
	public bool isTestPurchase;

	[JsonProperty("Receipt")]
	public string receipt;

	[JsonProperty("IsSubscription")]
	public bool isSubscription;

	[JsonProperty("ShopPackId")]
	public string shopPackId;

	[JsonProperty("ProductId")]
	public string productId;

	[JsonProperty("OfferId")]
	public string offerId;

	[JsonProperty("Price")]
	public float price;

	[JsonProperty("TransactionId")]
	public string transactionId;

	[JsonProperty("Loot")]
	public IReadOnlyList<IDataModelItem> loot;

	[JsonProperty("IsSayKitBillingService")]
	public bool isSayKitBillingService;
}
