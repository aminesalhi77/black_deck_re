namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersFragmentsHelp : NetworkParametersBase
{
	[JsonProperty("MaxFragmentsCount")]
	public int MaxFragmentsCount; //Field offset: 0x88
	[JsonProperty("CardId")]
	public string CardId; //Field offset: 0x90
	[JsonProperty("CurrentMessageId")]
	public string CurrentMessageId; //Field offset: 0x98
	[JsonProperty("RequestDuration")]
	public int RequestDuration; //Field offset: 0xA0

	public NetworkParametersFragmentsHelp() { }

}

