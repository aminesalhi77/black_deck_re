namespace BlackDeck;

public class NetworkParametersGuildCheatAddTime : NetworkParametersBase
{
	[JsonProperty("Action")]
	[Nullable(1)]
	public string Action; //Field offset: 0x88
	[JsonProperty("AddTimeMinutes")]
	public int AddTimeMinutes; //Field offset: 0x90

	public NetworkParametersGuildCheatAddTime() { }

}

