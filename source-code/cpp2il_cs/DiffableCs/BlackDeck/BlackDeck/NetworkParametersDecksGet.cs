namespace BlackDeck;

public class NetworkParametersDecksGet : NetworkParametersBase
{
	[JsonProperty("decks")]
	[Nullable(1)]
	public IReadOnlyList<String> decks; //Field offset: 0x88

	public NetworkParametersDecksGet() { }

}

