using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkInventoryItem
{
	[JsonProperty("TransactionId")]
	public string transactionId;

	[JsonProperty("ShopPackId")]
	public string shopPackId;

	[JsonProperty("ProductId")]
	public string productId;

	[JsonProperty("OfferId")]
	public string offerId;

	[JsonProperty("Time")]
	public long time;

	[JsonProperty("Price")]
	public float price;

	[JsonProperty("IsConsumed")]
	public bool isConsumed;

	[JsonProperty("Loot")]
	public IReadOnlyList<IDataModelItem> loot;
}
