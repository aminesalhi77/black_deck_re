namespace BlackDeck;

public class NetworkParametersGuildAddExp : NetworkParametersBase
{
	[JsonProperty("AddExp")]
	public int AddExp; //Field offset: 0x88
	[JsonProperty("MaxExp")]
	public int MaxExp; //Field offset: 0x8C

	public NetworkParametersGuildAddExp() { }

}

