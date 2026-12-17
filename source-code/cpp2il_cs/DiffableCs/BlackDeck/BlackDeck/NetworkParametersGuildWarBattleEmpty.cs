namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkParametersGuildWarBattleEmpty : NetworkParametersBase
{
	[JsonProperty("war_id")]
	public string WarId; //Field offset: 0x88
	[JsonProperty("actions")]
	public List<NetworkGuildWarAction> Actions; //Field offset: 0x90

	public NetworkParametersGuildWarBattleEmpty() { }

}

