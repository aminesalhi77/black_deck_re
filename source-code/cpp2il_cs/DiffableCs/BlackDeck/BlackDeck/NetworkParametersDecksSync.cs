namespace BlackDeck;

public class NetworkParametersDecksSync : NetworkParametersBase
{
	[JsonProperty("decks")]
	[Nullable(1)]
	public IReadOnlyList<NetworkPlayerDeck> decks; //Field offset: 0x88

	public NetworkParametersDecksSync() { }

}

