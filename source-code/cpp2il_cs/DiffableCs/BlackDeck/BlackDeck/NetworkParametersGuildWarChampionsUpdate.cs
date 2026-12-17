namespace BlackDeck;

public sealed class NetworkParametersGuildWarChampionsUpdate : NetworkParametersBase
{
	[JsonProperty("users_ids")]
	[Nullable(1)]
	public List<String> UserIds; //Field offset: 0x88
	[JsonProperty("auto_champions")]
	public bool AutoChampions; //Field offset: 0x90

	public NetworkParametersGuildWarChampionsUpdate() { }

}

