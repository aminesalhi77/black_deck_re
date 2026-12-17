namespace BlackDeck;

public class NetworkParametersGuildRemoveFragmentsHelp : NetworkParametersBase
{
	[JsonProperty("MessageId")]
	[Nullable(1)]
	public string MessageId; //Field offset: 0x88

	public NetworkParametersGuildRemoveFragmentsHelp() { }

}

