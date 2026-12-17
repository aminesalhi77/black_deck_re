using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelMarketLootItem
{
	[JsonProperty("Item")]
	public DataModelItem Item;

	[JsonProperty("Id")]
	public string Id;

	[JsonProperty("Price")]
	public int Price;

	[JsonProperty("IsPurchase")]
	public bool IsPurchase;

	[JsonConstructor]
	public DataModelMarketLootItem()
	{
	}

	public DataModelMarketLootItem(string id, int price)
	{
	}
}
