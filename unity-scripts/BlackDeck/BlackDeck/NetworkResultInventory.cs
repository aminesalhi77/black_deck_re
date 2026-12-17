using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultInventory : NetworkBackendResult
{
	[JsonProperty("Items")]
	public List<NetworkInventoryItem> items;
}
