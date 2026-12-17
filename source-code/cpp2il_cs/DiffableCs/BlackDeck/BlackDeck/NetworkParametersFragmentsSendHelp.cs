namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersFragmentsSendHelp : NetworkParametersBase
{
	[JsonProperty("TargetUser")]
	public string TargetUser; //Field offset: 0x88
	[JsonProperty("MessageId")]
	public string MessageId; //Field offset: 0x90
	[JsonProperty("Count")]
	public int Count; //Field offset: 0x98
	[JsonProperty("AddExp")]
	public int AddExp; //Field offset: 0x9C
	[JsonProperty("MaxExp")]
	public int MaxExp; //Field offset: 0xA0

	public NetworkParametersFragmentsSendHelp() { }

}

