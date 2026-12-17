namespace BlackDeck;

public class NetworkParametersCheatGuildWarDelete : NetworkParametersBase
{
	[JsonProperty("war_ids")]
	[Nullable(1)]
	public List<String> warIds; //Field offset: 0x88

	public NetworkParametersCheatGuildWarDelete() { }

}

