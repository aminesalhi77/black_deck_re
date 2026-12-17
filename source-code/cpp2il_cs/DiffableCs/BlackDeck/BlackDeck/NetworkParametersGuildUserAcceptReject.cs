namespace BlackDeck;

public class NetworkParametersGuildUserAcceptReject : NetworkParametersUser
{
	[JsonProperty("MessageId")]
	[Nullable(1)]
	public string MessageId; //Field offset: 0x90
	[JsonProperty("BanDuration")]
	public long BanDuration; //Field offset: 0x98

	public NetworkParametersGuildUserAcceptReject() { }

}

