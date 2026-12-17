namespace BlackDeck;

public class NetworkParametersGuildUserDemote : NetworkParametersUser
{
	[JsonProperty("BanDuration")]
	public long BanDuration; //Field offset: 0x90
	[JsonProperty("ClearMessages")]
	public bool ClearMessages; //Field offset: 0x98

	public NetworkParametersGuildUserDemote() { }

}

