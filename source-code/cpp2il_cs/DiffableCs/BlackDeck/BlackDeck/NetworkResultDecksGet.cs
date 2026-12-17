namespace BlackDeck;

public class NetworkResultDecksGet : NetworkBackendResult
{
	[JsonProperty("decks")]
	[Nullable(1)]
	public IReadOnlyList<NetworkPlayerDeck> decks; //Field offset: 0x48

	public NetworkResultDecksGet() { }

}

