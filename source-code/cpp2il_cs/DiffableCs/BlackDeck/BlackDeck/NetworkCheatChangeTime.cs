namespace BlackDeck;

public class NetworkCheatChangeTime : NetworkParametersBase
{
	[JsonProperty("offset")]
	public long offset; //Field offset: 0x88

	public NetworkCheatChangeTime() { }

}

