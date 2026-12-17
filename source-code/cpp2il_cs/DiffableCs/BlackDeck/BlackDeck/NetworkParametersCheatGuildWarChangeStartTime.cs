namespace BlackDeck;

public class NetworkParametersCheatGuildWarChangeStartTime : NetworkParametersBase
{
	[JsonProperty("war_id")]
	[Nullable(1)]
	public string warId; //Field offset: 0x88
	[JsonProperty("date_start")]
	public long dateStart; //Field offset: 0x90

	public NetworkParametersCheatGuildWarChangeStartTime() { }

}

