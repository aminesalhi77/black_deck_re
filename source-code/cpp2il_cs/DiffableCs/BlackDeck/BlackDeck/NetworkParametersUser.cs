namespace BlackDeck;

public class NetworkParametersUser : NetworkParametersBase
{
	[JsonProperty("UserId")]
	[Nullable(1)]
	public string UserId; //Field offset: 0x88

	public NetworkParametersUser() { }

}

