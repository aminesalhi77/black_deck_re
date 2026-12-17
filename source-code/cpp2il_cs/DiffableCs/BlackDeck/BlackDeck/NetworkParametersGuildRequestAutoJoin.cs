namespace BlackDeck;

public class NetworkParametersGuildRequestAutoJoin : NetworkParametersBase
{
	[JsonProperty("LangTag")]
	[Nullable(1)]
	public string LangTag; //Field offset: 0x88

	public NetworkParametersGuildRequestAutoJoin() { }

}

