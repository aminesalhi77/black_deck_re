using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelMarketSlot
{
	[JsonProperty("IsLock")]
	public bool IsLock;

	[JsonProperty("LootItem")]
	public DataModelMarketLootItem LootItem;

	[JsonConstructor]
	private DataModelMarketSlot()
	{
	}

	public DataModelMarketSlot(bool isLock, DataModelMarketLootItem item)
	{
	}
}
