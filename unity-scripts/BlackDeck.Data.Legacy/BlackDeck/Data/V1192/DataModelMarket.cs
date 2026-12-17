using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelMarket
{
	[JsonProperty("RefreshTime")]
	public long RefreshTime;

	[JsonProperty("Slots")]
	public List<DataModelMarketSlot> Slots;

	[JsonProperty("BuyCap")]
	public Dictionary<string, int> BuyCap;

	[JsonProperty("Refreshed")]
	public bool Refreshed;
}
