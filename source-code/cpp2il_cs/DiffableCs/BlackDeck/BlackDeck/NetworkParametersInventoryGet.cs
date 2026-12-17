namespace BlackDeck;

public class NetworkParametersInventoryGet : NetworkParametersBase
{
	[JsonProperty("IsAll")]
	public bool IsAll; //Field offset: 0x88

	public NetworkParametersInventoryGet() { }

}

