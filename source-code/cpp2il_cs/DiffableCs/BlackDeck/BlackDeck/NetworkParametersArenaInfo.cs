namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersArenaInfo : NetworkParametersBase
{
	[JsonProperty("PlayersIds")]
	public IReadOnlyList<String> PlayersIds; //Field offset: 0x88
	[JsonProperty("PlayersExcludeAttack")]
	public IReadOnlyList<Boolean> PlayersExcludeAttack; //Field offset: 0x90
	[JsonProperty("PlayersExcludeDefend")]
	public IReadOnlyList<Boolean> PlayersExcludeDefend; //Field offset: 0x98
	[JsonProperty("IsGuildInfo")]
	public bool IsGuildInfo; //Field offset: 0xA0
	[JsonProperty("decks")]
	public List<String> Decks; //Field offset: 0xA8

	public NetworkParametersArenaInfo() { }

}

