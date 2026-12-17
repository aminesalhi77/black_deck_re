namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkParametersGuildWarBattleComplete : NetworkParametersBase
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction; //Field offset: 0x88
	[JsonProperty("defend_deck_id")]
	public string DefendDeckId; //Field offset: 0x90
	[JsonProperty("dead_cards")]
	public List<String> DeadCards; //Field offset: 0x98
	[JsonProperty("cards_count")]
	public int CardsCount; //Field offset: 0xA0
	[JsonProperty("points_all")]
	public int PointsAll; //Field offset: 0xA4

	public NetworkParametersGuildWarBattleComplete() { }

}

