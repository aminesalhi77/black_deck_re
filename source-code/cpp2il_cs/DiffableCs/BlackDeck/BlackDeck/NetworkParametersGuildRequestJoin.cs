namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersGuildRequestJoin : NetworkParametersBase
{
	[JsonProperty("GuildId")]
	public string GuildId; //Field offset: 0x88
	[JsonProperty("RequestMessage")]
	public string RequestMessage; //Field offset: 0x90

	public NetworkParametersGuildRequestJoin() { }

}

