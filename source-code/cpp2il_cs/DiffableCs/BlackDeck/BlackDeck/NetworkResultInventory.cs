namespace BlackDeck;

public sealed class NetworkResultInventory : NetworkBackendResult
{
	[JsonProperty("Items")]
	[Nullable(1)]
	public List<NetworkInventoryItem> items; //Field offset: 0x48

	public NetworkResultInventory() { }

}

