namespace BlackDeck;

public class NetworkParametersCdnConfigGet : NetworkParametersBase
{
	[JsonProperty("tags")]
	[Nullable(1)]
	public String[] tags; //Field offset: 0x88

	public NetworkParametersCdnConfigGet() { }

}

