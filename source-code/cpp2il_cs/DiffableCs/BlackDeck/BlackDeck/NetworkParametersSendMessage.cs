namespace BlackDeck;

public class NetworkParametersSendMessage : NetworkParametersBase
{
	[JsonProperty("Message")]
	[Nullable(1)]
	public string Message; //Field offset: 0x88

	public NetworkParametersSendMessage() { }

}

